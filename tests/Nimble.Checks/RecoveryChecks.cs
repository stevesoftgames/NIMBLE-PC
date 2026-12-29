using System.IO;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.Json;
using Nimble.Core;
using static Nimble.Core.DemoApp;

internal sealed class FixtureStore(string folder) : ISimulationStore
{
    public IDisposable Acquire() => new FileStream(Path.Combine(folder, "lease"),
        FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    private string FileFor(string name) => Path.Combine(folder, name + ".json");
    public Action<DemoApp>? AfterWrite;
    public bool DropJournal;

    private void Persist(string name, byte[] data)
    {
        var path = FileFor(name);
        var temp = path + Guid.NewGuid().ToString("N") + ".tmp";
        using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            stream.Write(data);
            stream.Flush(true);
        }
        File.Move(temp, path, overwrite: true);
    }

    public Journal? Load()
    {
        try
        {
            using var stream = File.OpenRead(FileFor("journal"));
            if (stream.Length > 8192) throw new InvalidDataException();
            byte[] bytes = new byte[stream.Length];
            stream.ReadExactly(bytes);
            return JournalFormat.Decode(bytes);
        }
        catch (FileNotFoundException) { return null; }
    }

    public void Save(Journal? journal)
    {
        if (DropJournal) return;
        if (journal == null) File.Delete(FileFor("journal"));
        else Persist("journal", JournalFormat.Encode(journal));
    }

    public bool? Read(DemoApp app)
    {
        try { return JsonSerializer.Deserialize<bool?>(File.ReadAllBytes(FileFor(app.ToString()))); }
        catch (FileNotFoundException) { return null; }
    }

    public void Write(DemoApp app, bool? value)
    {
        Persist(app.ToString(), JsonSerializer.SerializeToUtf8Bytes(value));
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

    private static DirectoryInfo PrivateFolder()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var owner = identity.User!;
        var acl = new DirectorySecurity();
        acl.SetAccessRuleProtection(true, false);
        acl.AddAccessRule(new FileSystemAccessRule(owner, FileSystemRights.FullControl,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
            PropagationFlags.None, AccessControlType.Allow));
        var folder = new DirectoryInfo(Path.Combine(Path.GetTempPath(), $"NimbleChecks-{Guid.NewGuid():N}"));
        folder.Create(acl);
        var actual = folder.GetAccessControl();
        var rules = actual.GetAccessRules(true, true, typeof(SecurityIdentifier));
        Require(actual.AreAccessRulesProtected && rules.Count == 1 && rules[0]!.IdentityReference.Equals(owner));
        return folder;
    }

    public static void Interrupt(bool restoring)
    {
        var folder = PrivateFolder();
        Console.WriteLine(folder.Name);
        Console.Out.Flush();
        var store = new FixtureStore(folder.FullName);
        var engine = new Recovery(store);
        store.Write(Music, true);
        if (!restoring) store.AfterWrite = _ => Environment.Exit(73);
        engine.Apply(new Dictionary<DemoApp, bool> { [Music] = false, [Chat] = false }, true);
        store.AfterWrite = _ => Environment.Exit(74);
        engine.Restore(Chat);
    }

    private static void Restart(bool restoring)
    {
        var start = new ProcessStartInfo(Environment.ProcessPath!)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true
        };
        if (Path.GetFileNameWithoutExtension(start.FileName).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            start.ArgumentList.Add(typeof(RecoveryChecks).Assembly.Location);
        start.ArgumentList.Add(restoring ? "--interrupt-restore" : "--interrupt-apply");
        using var child = Process.Start(start)!;
        if (!child.WaitForExit(15000))
        {
            child.Kill();
            throw new TimeoutException("Recovery child timed out.");
        }
        Require(child.ExitCode == (restoring ? 74 : 73));
        var name = child.StandardOutput.ReadLine()!;
        Require(name.StartsWith("NimbleChecks-") && Guid.TryParseExact(name[13..], "N", out _));
        var folder = new DirectoryInfo(Path.Combine(Path.GetTempPath(), name));
        try
        {
            var store = new FixtureStore(folder.FullName);
            var engine = new Recovery(store);
            Require(store.Read(Music) == false && store.Load()?.Stage == (restoring ? Stage.Restoring : Stage.Applying));
            engine.Resume();
            engine.Resume();
            Require(store.Read(Chat) == null && store.Read(Music) == !restoring);
            engine.Restore();
            Require(store.Load() == null && store.Read(Music) == true);
        }
        finally { folder.Delete(true); }
    }

    public static void Run()
    {
        Restart(false);
        Restart(true);
        var folder = PrivateFolder();
        try
        {
            var store = new FixtureStore(folder.FullName);
            var engine = new Recovery(store);
            var plan = new Dictionary<DemoApp, bool> { [Music] = false, [Chat] = false };
            store.Write(Music, true);
            using (store.Acquire())
                Expect<IOException>(() => new Recovery(new FixtureStore(folder.FullName)).Apply(plan, true));
            var path = Path.Combine(folder.FullName, "journal.json");
            var valid = JournalFormat.Encode(new Journal(Stage.Applied, [new(Music, true, false)]));
            var damaged = valid.ToArray();
            damaged[^4] ^= 1;
            foreach (byte[] invalid in new byte[][] { valid[..20], damaged, "null"u8.ToArray(),
                "{\"Version\":2}"u8.ToArray(), new byte[8193] })
            {
                File.WriteAllBytes(path, invalid);
                Expect<InvalidDataException>(engine.Resume);
                Require(store.Read(Music) == true && File.ReadAllBytes(path).SequenceEqual(invalid));
            }
            store.Save(null);
            Console.WriteLine("PASS private ACL, exclusive access, damaged journals and interrupted child processes");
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
