/// <summary>
/// One helper on the icon bar: just its picture. Dimmed while the player cannot afford the next copy,
/// full colour when they can; clicking it hires one. While the mouse is over it, the tooltip shows
/// the helper's name, description and price. The small version of HelperRow.
/// ": ShopIcon" means this class inherits from ShopIcon. The picture, the button, the dimming, the click
/// and the tooltip all live there. What is left here is only what is special about a helper.
/// </summary>
public class HelperIcon : ShopIcon
{
    #region Private Fields

    // Given to us by Bind(); they only exist at runtime.
    private HelperManager _manager;

    // The one helper this icon shows.
    private HelperState _helper;

    #endregion

    #region Public Methods

    /// <summary>
    /// Connects this icon to one helper. Called once by ShopIconBar right after the icon is spawned.
    /// </summary>
    /// <param name="manager">The manager that owns the helper and handles buying.</param>
    /// <param name="helper">The helper this icon shows.</param>
    /// <param name="tooltip">The tooltip box to fill in while the mouse is over this icon.</param>
    public void Bind(HelperManager manager, HelperState helper, ShopTooltip tooltip)
    {
        _manager = manager;
        _helper = helper;

        // Setup is written in ShopIcon. It does the part that is the same for every icon.
        // The picture comes from the helper's data asset.
        Setup(helper.Definition.Icon, tooltip);
    }

    #endregion

    #region ShopIcon Overrides

    // "override" fills in a gap that ShopIcon left open. The name, the type and "protected" must match the gap exactly.
    // "=>" is the short way to write a property that only hands back one value.

    // The helper's name, from its data asset.
    protected override string Title => _helper.Definition.DisplayName;

    // What the helper does: the line from its data asset, then how many cats per second one more copy adds.
    // CatsPerSecondEach already includes milestones and bought upgrades, so the number is the real one.
    // The 2 asks NumberFormatter for up to two decimals, so 0.1 does not get rounded down to 0.
    protected override string Description =>
        _helper.Definition.Description + "\n" + "Gives: +" + NumberFormatter.Format(_helper.CatsPerSecondEach, 2) + " cats/sec";

    // The price of the next copy. It goes up with every copy owned.
    protected override double Price => _helper.NextCost;

    /// <summary>
    /// Whether the player has enough Love for the next copy of this helper.
    /// </summary>
    /// <returns>True when the next copy can be paid for.</returns>
    protected override bool CanAfford()
    {
        return _manager.CanAfford(_helper);
    }

    /// <summary>
    /// Hires one more copy of this helper. The manager decides whether the purchase goes through.
    /// </summary>
    protected override void Buy()
    {
        _manager.TryBuy(_helper);
    }

    #endregion
}