using Abyss.Core;

namespace UiTransitions;

/// <summary>
/// Settings, <c>ui/settings-panel.ui</c>: three tabs, each with its page. A tab picked gives the tabs
/// a class saying which, which slides the marker under it, and its page the class <c>shown</c>, which
/// slides it in as the last one slides out. The settings are for show, but Reduce Motion: it makes
/// every move of the game instant.
/// </summary>
partial class SettingsPanel : IPanel
{
    /// <summary>The class on the tabs for each tab picked, which places the marker.</summary>
    private static readonly string[] Marks = { "on-audio", "on-video", "on-controls" };

    /// <summary>How long a switch's knob takes to slide across: the theme's <c>.toggle-knob</c> transition.</summary>
    private static readonly TimeSpan Sliding = TimeSpan.FromSeconds(0.4);

    /// <inheritdoc/>
    public event Action? Dismissed;

    /// <summary>Reduce Motion turned on or off.</summary>
    public event Action<bool>? ReduceMotionChanged;

    private int _picked;

    partial void OnShown()
    {
        PlayMusic.Checked = true;
        Fullscreen.Checked = true;
        Vibration.Checked = true;
    }

    /// <inheritdoc/>
    public void Open()
    {
        Overlay.AddClass("open");
        Tab(_picked).Focus();
    }

    /// <inheritdoc/>
    public void Close() => Overlay.RemoveClass("open");

    partial void OnAudioTabClicked() => Pick(0);

    partial void OnVideoTabClicked() => Pick(1);

    partial void OnControlsTabClicked() => Pick(2);

    partial void OnReduceMotionToggled(bool on) => _ = Reduce(on);

    partial void OnDoneClicked() => Dismissed?.Invoke();

    /// <summary>
    /// Reduces motion once the Reduce Motion switch has slid across, so it moves as every switch
    /// does, and lets motion back at once; nothing where the switch was turned back meanwhile.
    /// </summary>
    private async Task Reduce(bool on)
    {
        if (on)
        {
            await Task.Delay(Sliding);
        }

        if (ReduceMotion.Checked == on)
        {
            ReduceMotionChanged?.Invoke(on);
        }
    }

    private void Pick(int tab)
    {
        _picked = tab;
        for (int at = 0; at < Marks.Length; at++)
        {
            Tabs.ToggleClass(Marks[at], at == tab);
            Tab(at).ToggleClass("picked", at == tab);
            Page(at).ToggleClass("shown", at == tab);
        }
    }

    private UiElement Tab(int at) => at switch { 0 => AudioTab, 1 => VideoTab, _ => ControlsTab };

    private UiElement Page(int at) => at switch { 0 => AudioPage, 1 => VideoPage, _ => ControlsPage };
}
