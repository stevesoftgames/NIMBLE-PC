using System.IO;
using System.Text.Json;
using Nimble.Core;
using static Nimble.Core.DemoApp;

internal sealed class FixtureStore(string folder) : ISimulationStore
{
    private string FileFor(string name) => Path.Combine(folder, name + ".json");
    public Action<DemoApp>? AfterWrite;
    public bool DropJournal;

    private void Persist<T>(string name, T data)
    {
        var path = FileFor(name);
        var temp = path + ".tmp";
        using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            JsonSerializer.Serialize(stream, data);
            stream.Flush(true);
        }
        File.Move(temp, path, overwrite: true);
    }

    public Journal? Load() => File.Exists(FileFor("journal"))
        ? JsonSerializer.Deserialize<Journal>(File.ReadAllBytes(FileFor("journal"))) : null;

    public void Save(Journal? journal)
    {
        if (!DropJournal) Persist("journal", journal);
    }

    public bool? Read(DemoApp app) => File.Exists(FileFor(app.ToString()))
        ? JsonSerializer.Deserialize<bool?>(File.ReadAllBytes(FileFor(app.ToString()))) : null;

    public void Write(DemoApp app, bool? value)
    {
        Persist(app.ToString(), value);
        AfterWrite?.Invoke(app);
    }
}

internal static class RecoveryChecks
{
    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Recovery check failed.");
    }

    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }

    public static void Run()
    {
        var folder = Directory.CreateTempSubdirectory("NimbleChecks-");
        try
        {
            var store = new FixtureStore(folder.FullName);
            var engine = new Recovery(store);
            var plan = new Dictionary<DemoApp, bool> { [Music] = false, [Chat] = false };
            store.Write(Music, true);
            Expect<InvalidOperationException>(() => engine.Apply(plan));
            Require(store.Load() == null && store.Read(Music) == true);
            store.DropJournal = true;
            Expect<IOException>(() => engine.Apply(plan, true));
            Require(store.Read(Music) == true);
            store.DropJournal = false;
            engine.Apply(plan, true);
            engine.Resume();
            Require(store.Read(Chat) == false);
            engine.Restore(Music);
            Require(store.Read(Music) == true && store.Read(Chat) == false);
            engine.Restore();
            Require(store.Read(Chat) == null && store.Load() == null);

            List<DemoApp> writes = [];
            store.AfterWrite = app =>
            {
                writes.Add(app);
                if (writes.Count == 2) throw new IOException("Injected after second write");
            };
            Expect<IOException>(() => engine.Apply(plan, true));
            Require(writes.SequenceEqual([Music, Chat, Chat, Music]) &&
                    store.Read(Music) == true && store.Read(Chat) == null && store.Load() == null);
            store.AfterWrite = null;

            // Reopen durable fixtures at the boundary between the two writes.
            store.Save(new Journal(Stage.Applying, [new(Music, true, false), new(Chat, null, false)], Attempted: 1));
            store.Write(Music, false);
            store.Write(Chat, false);
            new Recovery(new FixtureStore(folder.FullName)).Resume();
            Require(store.Read(Music) == true && store.Read(Chat) == false && store.Load() == null);
            store.Write(Chat, null);

            engine.Apply(plan, true);
            store.Write(Chat, true);
            Expect<AggregateException>(() => engine.Restore());
            Require(store.Read(Chat) == true && store.Read(Music) == true && store.Load()?.Stage == Stage.Restoring);
            store.Write(Chat, false);
            store.Write(Music, false);
            new Recovery(new FixtureStore(folder.FullName)).Resume();
            Require(store.Read(Chat) == null && store.Read(Music) == false && store.Load() == null);
            store.Write(Music, true);
            store.Save(new Journal(Stage.Applying, [new(Music, true, true)]));
            Expect<InvalidDataException>(engine.Resume);
            Require(store.Read(Music) == true);
            Console.WriteLine("PASS backup verification, consent, reverse rollback, restart, conflict, retry and undo");
        }
        finally { folder.Delete(recursive: true); }
    }
}
