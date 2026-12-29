namespace Nimble.Core;

// Sandbox contract. Only fictional apps are addressable.
public enum DemoApp { Music, Chat }
public enum Stage { Applying, Applied, Restoring }
public record Change(DemoApp App, bool? Original, bool Proposed);
public record Journal(Stage Stage, Change[] Entries, DemoApp? RestoreOnly = null, int Attempted = 0);

public interface ISimulationStore
{
    IDisposable Acquire();
    bool? Read(DemoApp app);
    void Write(DemoApp app, bool? value);
    Journal? Load();
    void Save(Journal? journal);
}

public sealed class Recovery(ISimulationStore store)
{
    private Journal? Load()
    {
        var journal = store.Load();
        if (journal == null) return null;
        if (!Enum.IsDefined(journal.Stage) || journal.Entries is not { Length: 1 or 2 } ||
            journal.Attempted < 0 || journal.Attempted > journal.Entries.Length ||
            (journal.Stage != Stage.Applying && journal.Attempted != 0) ||
            journal.Entries.Any(e => e == null || !Enum.IsDefined(e.App) || e.Original == e.Proposed) ||
            journal.Entries.Select(e => e.App).Distinct().Count() != journal.Entries.Length ||
            (journal.RestoreOnly is { } app && (journal.Stage != Stage.Restoring ||
                !journal.Entries.Any(e => e.App == app))))
            throw new InvalidDataException("Invalid simulation journal.");
        return journal;
    }

    private void Save(Journal? next)
    {
        store.Save(next);
        var saved = Load();
        if (saved?.Stage != next?.Stage || saved?.RestoreOnly != next?.RestoreOnly ||
            saved?.Attempted != next?.Attempted ||
            (next != null && !next.Entries.SequenceEqual(saved!.Entries)))
            throw new IOException("Could not verify the simulation backup.");
    }

    public void Apply(IReadOnlyDictionary<DemoApp, bool> plan, bool approved = false)
    {
        using var lease = store.Acquire();
        if (Load() != null) throw new InvalidOperationException("Restore the existing preview first.");
        if (plan.Keys.Any(k => !Enum.IsDefined(k))) throw new ArgumentException("Unknown sample app.");
        var entries = plan.Select(p => new Change(p.Key, store.Read(p.Key), p.Value))
            .Where(e => e.Original != e.Proposed).ToArray();
        if (entries.Length == 0) return;
        // Creating a missing sample preference models a higher-risk operation.
        if (!approved && entries.Any(e => e.Original == null))
            throw new InvalidOperationException("Explicit approval required.");

        var pending = new Journal(Stage.Applying, entries);
        Save(pending);
        try
        {
            foreach (var entry in entries)
            {
                if (store.Read(entry.App) != entry.Original)
                    throw new InvalidOperationException("The original sample changed.");
                pending = pending with { Attempted = pending.Attempted + 1 };
                Save(pending);
                WriteVerified(entry.App, entry.Proposed);
            }
            Save(new Journal(Stage.Applied, entries));
        }
        catch (Exception failure)
        {
            try { RestoreLocked(null); }
            catch (Exception rollback) { throw new AggregateException(failure, rollback); }
            throw;
        }
    }

    private void WriteVerified(DemoApp app, bool? value)
    {
        store.Write(app, value);
        if (store.Read(app) != value) throw new IOException("Sample write verification failed.");
    }

    public void Resume()
    {
        using var lease = store.Acquire();
        var journal = Load();
        if (journal is { Stage: Stage.Applying or Stage.Restoring }) RestoreLocked(journal.RestoreOnly);
    }

    public void Restore(DemoApp? only = null)
    {
        using var lease = store.Acquire();
        RestoreLocked(only);
    }

    private void RestoreLocked(DemoApp? only)
    {
        var journal = Load();
        if (journal == null) return;
        if (journal.Stage != Stage.Applied && journal.RestoreOnly != only)
            throw new InvalidOperationException("Resume pending recovery first.");
        if (only != null && !journal.Entries.Any(e => e.App == only)) return;

        if (journal.Stage == Stage.Applying)
        {
            if (journal.Attempted == 0) { Save(null); return; }
            journal = new Journal(Stage.Restoring, journal.Entries[..journal.Attempted]);
        }
        Save(journal with { Stage = Stage.Restoring, RestoreOnly = only });
        List<Exception> failures = [];
        foreach (var entry in journal.Entries.Reverse())
        {
            if (only != null && entry.App != only) continue;
            try
            {
                var current = store.Read(entry.App);
                if (current != entry.Original && current != entry.Proposed)
                    throw new InvalidOperationException($"Conflict for {entry.App}. Preserving the new value.");
                if (current != entry.Original) WriteVerified(entry.App, entry.Original);
            }
            catch (Exception problem) { failures.Add(problem); continue; }
            var remaining = journal.Entries.Where(e => e.App != entry.App).ToArray();
            journal = new Journal(only == null ? Stage.Restoring : Stage.Applied, remaining);
            Save(remaining.Length == 0 ? null : journal);
        }
        if (failures.Count != 0) throw new AggregateException(failures);
    }
}
