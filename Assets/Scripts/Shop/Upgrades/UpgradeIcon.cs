using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One upgrade on the icon bar. Hidden until its upgrade is unlocked, and again once it is bought.
/// Dimmed while the player cannot afford it; clicking it buys it. While the mouse is over it, the tooltip
/// shows the upgrade's name, description and price. The small version of UpgradeRow.
/// </summary>
public class UpgradeIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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

    // The tooltip box shared by every icon on the bar.
    private ShopTooltip _tooltip;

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
    /// Unity calls OnDisable when the icon is switched off. That happens the moment the upgrade is bought,
    /// with the mouse still on the icon. A switched-off icon never gets OnPointerExit, so the tooltip is put away here.
    /// </summary>
    private void OnDisable()
    {
        HideTooltip();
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
    /// <param name="tooltip">The tooltip box to fill in while the mouse is over this icon.</param>
    public void Bind(UpgradeManager upgrades, HelperManager helpers, UpgradeDefinition upgrade, ShopTooltip tooltip)
    {
        _upgrades = upgrades;
        _helpers = helpers;
        _upgrade = upgrade;
        _tooltip = tooltip;

        _iconImage.sprite = upgrade.Icon;

        _button.onClick.AddListener(OnClicked);
        _upgrades.Changed += Refresh;
        _helpers.Changed += Refresh;

        // Show the right state right away, including hiding the icon if the upgrade is still locked.
        Refresh();
    }

    /// <summary>
    /// Unity's UI calls this when the mouse moves onto the icon.
    /// </summary>
    /// <param name="eventData">Details about the mouse. Not needed here.</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowTooltip();
    }

    /// <summary>
    /// Unity's UI calls this when the mouse moves off the icon.
    /// </summary>
    /// <param name="eventData">Details about the mouse. Not needed here.</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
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

    /// <summary>
    /// Fills the tooltip with this upgrade's name, description and price.
    /// </summary>
    private void ShowTooltip()
    {
        // Guard: no tooltip was handed over, or the icon is not bound yet.
        if (_tooltip == null || _upgrade == null)
        {
            return;
        }

        string price = $"{NumberFormatter.Format(_upgrade.Cost)} Love";

        // Every UI picture knows its own rectangle on the screen: rectTransform. The picture is on this same object,
        // so its rectangle is the icon's rectangle.
        _tooltip.Show(_iconImage.rectTransform, _upgrade.DisplayName, _upgrade.Description, price);
    }

    /// <summary>
    /// Puts the tooltip away if it is showing for this icon.
    /// </summary>
    private void HideTooltip()
    {
        // Guard: no tooltip was handed over. A destroyed object also counts as null in Unity.
        if (_tooltip == null)
        {
            return;
        }

        _tooltip.Hide(_iconImage.rectTransform);
    }

    #endregion
}