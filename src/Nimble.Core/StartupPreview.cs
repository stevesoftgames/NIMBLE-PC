namespace Nimble.Core;

// Only fictional state lives here. No machine settings or write adapters.
public sealed record SampleApps(bool Music, bool Chat);

public sealed class StartupPreview(SampleApps initial)
{
    private SampleApps? backup;
    public SampleApps Current { get; private set; } = initial;
    public bool CanUndo => backup != null;

    public bool Run(bool music, bool chat)
    {
        if (CanUndo) return false;
        var proposed = Current with
        {
            Music = Current.Music && !music,
            Chat = Current.Chat && !chat
        };
        if (proposed == Current) return false;
        backup = Current;
        Current = proposed;
        return true;
    }

    public void Undo()
    {
        if (backup is null) return;
        Current = backup;
        backup = null;
    }
}
