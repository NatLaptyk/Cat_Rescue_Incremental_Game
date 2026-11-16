using UnityEngine;

/// <summary>
/// The designer-facing data for one upgrade: what it costs, what it multiplies, by how much,
/// and when it appears in the shop. One asset per upgrade, like HelperDefinition.
/// </summary>
[CreateAssetMenu(fileName = "Upgrade_New", menuName = "Cat Rescue/Upgrade Definition")]
public class UpgradeDefinition : ScriptableObject
{
    #region Serialized Fields

    // The name shown in the shop.
    [SerializeField] private string _displayName = "Glow Dot";

    // One line shown under the name. [TextArea] gives the Inspector a bigger box to type in.
    [SerializeField, TextArea] private string _description = "Clicks rescue twice as many cats.";

    // Price in Love. Upgrades are bought once, so there is no growth.
    [SerializeField] private double _cost = 100;

    // Which number this upgrade multiplies.
    [SerializeField] private UpgradeEffect _effect = UpgradeEffect.ClickMultiplier;

    // By how much. 2 doubles it; 1.5 adds half.
    [SerializeField] private double _multiplier = 2;

    // Only used when Effect is HelperMultiplier: the helper that gets the bonus.
    [SerializeField] private HelperDefinition _targetHelper;

    // Optional unlock: hidden until the player owns RequiredOwned of this helper. Leave empty for "always shown".
    [SerializeField] private HelperDefinition _requiredHelper;

    // How many of RequiredHelper the player must own before the upgrade appears.
    [SerializeField] private int _requiredOwned = 1;

    // The small picture shown on the icon bar.
    [SerializeField] private Sprite _icon;

    #endregion

    #region Properties

    // The name shown in the shop.
    public string DisplayName => _displayName;

    // The one-line description.
    public string Description => _description;

    // Price in Love.
    public double Cost => _cost;

    // What it multiplies.
    public UpgradeEffect Effect => _effect;

    // By how much.
    public double Multiplier => _multiplier;

    // The helper it boosts (HelperMultiplier only).
    public HelperDefinition TargetHelper => _targetHelper;

    // The helper whose count unlocks it, or null.
    public HelperDefinition RequiredHelper => _requiredHelper;

    // How many of RequiredHelper unlock it.
    public int RequiredOwned => _requiredOwned;

    // The small picture for the icon bar.
    public Sprite Icon => _icon;

    #endregion
}