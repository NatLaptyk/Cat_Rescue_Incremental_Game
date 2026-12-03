/// <summary>
/// One upgrade on the icon bar. Hidden until its upgrade is unlocked, and again once it is bought.
/// Dimmed while the player cannot afford it; clicking it buys it. While the mouse is over it, the tooltip
/// shows the upgrade's name, description and price. The small version of UpgradeRow.
/// ": ShopIcon" means this class inherits from ShopIcon. The picture, the button, the dimming, the click
/// and the tooltip all live there. What is left here is only what is special about an upgrade.
/// </summary>
public class UpgradeIcon : ShopIcon
{
    #region Private Fields

    // Given to us by Bind(); they only exist at runtime.
    private UpgradeManager _upgrades;

    // Needed so we refresh when a helper purchase unlocks this upgrade.
    private HelperManager _helpers;

    // The one upgrade this icon shows.
    private UpgradeDefinition _upgrade;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls OnDestroy when the icon is removed. Unsubscribes from both managers,
    /// then lets ShopIcon do its own clean-up.
    /// </summary>
    protected override void OnDestroy()
    {
        // Guard: an icon that was never bound has nothing to unsubscribe from.
        if (_upgrades != null)
        {
            _upgrades.Changed -= Refresh;
            _helpers.Changed -= Refresh;
        }

        // "base." runs ShopIcon's OnDestroy. Without this line the click listener would never be removed.
        base.OnDestroy();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Connects this icon to one upgrade. Called once by ShopIconBar right after the icon is spawned.
    /// </summary>
    /// <param name="upgrades">The manager that owns the upgrade and handles buying.</param>
    /// <param name="helpers">The helper manager, whose purchases can unlock this upgrade.</param>
    /// <param name="upgrade">The upgrade this icon shows.</param>
    /// <param name="tooltip">The tooltip box to fill in while the mouse is over this icon.</param>
    public void Bind(UpgradeManager upgrades, HelperManager helpers, UpgradeDefinition upgrade, ShopTooltip tooltip)
    {
        _upgrades = upgrades;
        _helpers = helpers;
        _upgrade = upgrade;

        // Setup is written in ShopIcon. It does the part that is the same for every icon.
        Setup(upgrade.Icon, tooltip);

        _upgrades.Changed += Refresh;
        _helpers.Changed += Refresh;

        // Show the right state right away, including hiding the icon if the upgrade is still locked.
        Refresh();
    }

    #endregion

    #region ShopIcon Overrides

    // "override" fills in a gap that ShopIcon left open. The name, the type and "protected" must match the gap exactly.
    // "=>" is the short way to write a property that only hands back one value.

    // The upgrade's name, from its data asset.
    protected override string Title => _upgrade.DisplayName;

    // What the upgrade does: the line from its data asset, then a "Gives:" line built from its real numbers.
    // "\n" starts a new line inside the text.
    protected override string Description => _upgrade.Description + "\n" + BuildGivesLine();

    // An upgrade is bought once, so its price never changes.
    protected override double Price => _upgrade.Cost;

    /// <summary>
    /// Whether the player has enough Love for this upgrade.
    /// </summary>
    /// <returns>True when the upgrade can be paid for.</returns>
    protected override bool CanAfford()
    {
        return _upgrades.CanAfford(_upgrade);
    }

    /// <summary>
    /// Buys this upgrade. The manager decides whether the purchase goes through.
    /// </summary>
    protected override void Buy()
    {
        _upgrades.TryBuy(_upgrade);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Shows the icon only while the upgrade can be bought: unlocked and not yet owned.
    /// A hidden icon keeps its subscriptions, so it can come back.
    /// </summary>
    private void Refresh()
    {
        gameObject.SetActive(_upgrades.IsAvailable(_upgrade));
    }
    /// <summary>
    /// Writes what the upgrade gives, using the numbers in its data asset, so the tooltip can never disagree with them.
    /// </summary>
    /// <returns>A line such as "Gives: Volunteer x2".</returns>
    private string BuildGivesLine()
    {
        // ToString("0.##") writes the number with at most two decimals and drops the zeros: 2 becomes "2", 1.5 becomes "1.5".
        string amount = "x" + _upgrade.Multiplier.ToString("0.##");

        // A switch picks one branch depending on which choice the Effect dropdown holds.
        switch (_upgrade.Effect)
        {
            case UpgradeEffect.ClickMultiplier:
                return "Gives: cats per click " + amount;

            case UpgradeEffect.HelperMultiplier:
                // Guard: a designer forgot to pick the helper in the asset. Say so instead of crashing.
                if (_upgrade.TargetHelper == null)
                {
                    return "Gives: (no helper picked) " + amount;
                }

                return "Gives: " + _upgrade.TargetHelper.DisplayName + " " + amount;

            case UpgradeEffect.GlobalMultiplier:
                return "Gives: everything " + amount;

            // "default" catches any choice added to the enum later that this switch does not know about yet.
            default:
                return "Gives: " + amount;
        }
    }

    #endregion
}