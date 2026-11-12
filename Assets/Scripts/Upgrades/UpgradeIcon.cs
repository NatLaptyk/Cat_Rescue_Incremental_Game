using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One upgrade on the icon bar. Hidden until its upgrade is unlocked, and again once it is bought.
/// Dimmed while the player cannot afford it; clicking it buys it. The small version of UpgradeRow.
/// </summary>
public class UpgradeIcon : MonoBehaviour
{
    #region Serialized Fields

    // The picture. It is also the Button's Target Graphic, so the Button can tint it.
    [SerializeField] private Image _iconImage;

    // The button on this same object.
    [SerializeField] private Button _button;

    #endregion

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
    /// Unity calls Update once per frame (not while the icon is hidden). It only delegates.
    /// </summary>
    private void Update()
    {
        UpdateAffordability();
    }

    /// <summary>
    /// Unity calls OnDestroy when the icon is removed. Unsubscribes from both managers.
    /// </summary>
    private void OnDestroy()
    {
        // Guard: an icon that was never bound has nothing to unsubscribe from.
        if (_upgrades != null)
        {
            _upgrades.Changed -= Refresh;
            _helpers.Changed -= Refresh;
        }

        _button.onClick.RemoveListener(OnClicked);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Connects this icon to one upgrade. Called once by ShopIconBar right after the icon is spawned.
    /// </summary>
    /// <param name="upgrades">The manager that owns the upgrade and handles buying.</param>
    /// <param name="helpers">The helper manager, whose purchases can unlock this upgrade.</param>
    /// <param name="upgrade">The upgrade this icon shows.</param>
    public void Bind(UpgradeManager upgrades, HelperManager helpers, UpgradeDefinition upgrade)
    {
        _upgrades = upgrades;
        _helpers = helpers;
        _upgrade = upgrade;

        _iconImage.sprite = upgrade.Icon;

        _button.onClick.AddListener(OnClicked);
        _upgrades.Changed += Refresh;
        _helpers.Changed += Refresh;

        // Show the right state right away, including hiding the icon if the upgrade is still locked.
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Dims the icon when the player cannot afford the upgrade.
    /// </summary>
    private void UpdateAffordability()
    {
        // Guard: the icon is not bound yet.
        if (_upgrade == null)
        {
            return;
        }

        _button.interactable = _upgrades.CanAfford(_upgrade);
    }

    /// <summary>
    /// Runs when the icon is clicked. The manager decides whether the purchase goes through.
    /// </summary>
    private void OnClicked()
    {
        _upgrades.TryBuy(_upgrade);
    }

    /// <summary>
    /// Shows the icon only while the upgrade can be bought: unlocked and not yet owned.
    /// A hidden icon keeps its subscriptions, so it can come back.
    /// </summary>
    private void Refresh()
    {
        gameObject.SetActive(_upgrades.IsAvailable(_upgrade));
    }

    #endregion
}
