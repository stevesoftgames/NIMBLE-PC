namespace Nimble.Core;

// The desktop preview uses the same recovery engine as the isolated disk fixtures.
// No user settings or journals are persisted by the desktop application.
public sealed class StartupPreview(SampleApps initial)
{
    private sealed class MemoryStore(SampleApps apps) : ISimulationStore
    {
        private readonly SemaphoreSlim gate = new(1, 1);
        private sealed class Lease(SemaphoreSlim gate) : IDisposable
        {
            public void Dispose() => gate.Release();
        }

        public IDisposable Acquire()
        {
            if (!gate.Wait(0)) throw new InvalidOperationException("Preview busy.");
            return new Lease(gate);
        }
        public SampleApps Current { get; private set; } = apps;
        private Journal? journal;
        public Journal? Load() => journal;
        public void Save(Journal? value) => journal = value;
        public bool? Read(DemoApp app) => app == DemoApp.Music ? Current.Music : Current.Chat;
        public void Write(DemoApp app, bool? value)
        {
            if (value == null) throw new InvalidOperationException("Missing preview value.");
            Current = app == DemoApp.Music ? Current with { Music = value.Value } : Current with { Chat = value.Value };
        }
    }

    private readonly MemoryStore store = new(initial);
    public SampleApps Current => store.Current;
    public bool CanUndo => store.Load() != null;
    public bool CanRestore(DemoApp app) => store.Load()?.Entries.Any(e => e.App == app) == true;

    public bool Run(bool music, bool chat)
    {
        if (CanUndo) return false;
        Dictionary<DemoApp, bool> plan = [];
        if (music) plan.Add(DemoApp.Music, false);
        if (chat) plan.Add(DemoApp.Chat, false);
        new Recovery(store).Apply(plan);
        return CanUndo;
    }

    public void Undo(DemoApp? app = null) => new Recovery(store).Restore(app);
}

public sealed record SampleApps(bool Music, bool Chat);
