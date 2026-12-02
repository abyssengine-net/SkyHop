namespace SkyHop;

/// <summary>A level of the game, as its card shows it.</summary>
/// <param name="Number">Its number, from 1.</param>
/// <param name="Name">What it is called.</param>
/// <param name="Stars">The stars earned in it, from none to three.</param>
/// <param name="Locked">Whether it cannot be played yet.</param>
internal readonly record struct LevelInfo(int Number, string Name, int Stars, bool Locked);

/// <summary>
/// Level Select, <c>ui/level-select.ui</c>: a card for each level, each a <see cref="LevelCardView"/>
/// added to the grid as the panel is made. Its sheet deals them in one after another as it opens.
/// </summary>
partial class LevelSelectView : IPanel
{
    /// <summary>The game's levels.</summary>
    internal static readonly LevelInfo[] Levels =
    {
        new(1, "Breezy Meadow", 3, false),
        new(2, "Kite Hill", 3, false),
        new(3, "Cloud Steps", 2, false),
        new(4, "Rainbow Bridge", 1, false),
        new(5, "Windmill Way", 0, false),
        new(6, "Thunder Peak", 0, true),
        new(7, "Star Garden", 0, true),
        new(8, "Moon Hop", 0, true),
    };

    /// <inheritdoc/>
    public event Action? Dismissed;

    /// <summary>A level that can be played was picked.</summary>
    public event Action<LevelInfo>? Chosen;

    private LevelCardView? _first;

    partial void OnShown()
    {
        foreach (LevelInfo level in Levels)
        {
            LevelCardView card = Grid.Add<LevelCardView>();
            card.Show(level);
            card.Chosen += picked => Chosen?.Invoke(picked);
            _first ??= card;
        }
    }

    /// <inheritdoc/>
    public void Open()
    {
        Overlay.AddClass("open");
        _first?.Card.Focus();
    }

    /// <inheritdoc/>
    public void Close() => Overlay.RemoveClass("open");

    partial void OnBackClicked() => Dismissed?.Invoke();
}
