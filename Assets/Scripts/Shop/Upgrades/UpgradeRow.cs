using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// One line of the upgrade shop. Hidden until its upgrade is unlocked, and again once it is bought.
/// Listens to both managers: buying a helper can unlock an upgrade, buying an upgrade removes the row.
/// </summary>
public class UpgradeRow : MonoBehaviour
{
    #region Serialized Fields

    // The texts inside the row prefab. Drag them in on the prefab, not in the scene.
    [SerializeField] private TMP_Text _nameText;

    // The one-line description.
    [SerializeField] private TMP_Text _descriptionText;

    // The price.
    [SerializeField] private TMP_Text _costText;

    // The Buy button.
    [SerializeField] private Button _buyButton;

    // The upgrade's picture, the same one the icon bar shows.
    [SerializeField] private Image _iconImage;

    #endregion

    #region Private Fields

    // Given to us by Bind(); they only exist at runtime.
    private UpgradeManager _upgrades;

    // Needed so we refresh when a helper purchase unlocks this upgrade.
    private HelperManager _helpers;

    // The one upgrade this row shows.
    private UpgradeDefinition _upgrade;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame (not while the row is hidden). It only delegates.
    /// </summary>
    private void Update()
    {
        UpdateAffordability();
    }

    /// <summary>
    /// Unity calls OnDestroy when the row is removed. Unsubscribe from both managers, otherwise they
    /// would keep calling Refresh on a destroyed row and Unity would throw a MissingReferenceException.
    /// </summary>
    private void OnDestroy()
    {
        // Guard: a row that was never bound has nothing to unsubscribe from.
        if (_upgrades != null)
        {
            _upgrades.Changed -= Refresh;
            _helpers.Changed -= Refresh;
        }

        _buyButton.onClick.RemoveListener(OnBuyClicked);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Connects this row to one upgrade. Called once by UpgradeListUI right after the row is spawned.
    /// </summary>
    /// <param name="upgrades">The manager that owns the upgrade and handles buying.</param>
    /// <param name="helpers">The helper manager, whose purchases can unlock this upgrade.</param>
    /// <param name="upgrade">The upgrade this row shows.</param>
    public void Bind(UpgradeManager upgrades, HelperManager helpers, UpgradeDefinition upgrade)
    {
        _upgrades = upgrades;
        _helpers = helpers;
        _upgrade = upgrade;
        ShowIcon(upgrade.Icon);

        _buyButton.onClick.AddListener(OnBuyClicked);
        _upgrades.Changed += Refresh;
        _helpers.Changed += Refresh;

        // Show the right state right away, including hiding the row if the upgrade is still locked.
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Greys the Buy button out when the player cannot afford the upgrade. Polled every frame because Love changes every frame.
    /// </summary>
    private void UpdateAffordability()
    {
        // Guard: the row is not bound yet.
        if (_upgrade == null)
        {
            return;
        }

        _buyButton.interactable = _upgrades.CanAfford(_upgrade);
    }

    /// <summary>
    /// Runs when the Buy button is clicked. The manager decides whether the purchase goes through.
    /// </summary>
    private void OnBuyClicked()
    {
        _upgrades.TryBuy(_upgrade);
    }

    /// <summary>
    /// Rewrites the texts and shows or hides the whole row. A hidden row keeps its subscriptions, so it can come back.
    /// </summary>
    private void Refresh()
    {
        _nameText.text = _upgrade.DisplayName;
        _descriptionText.text = _upgrade.Description;
        _costText.text = $"{NumberFormatter.Format(_upgrade.Cost)} Love";

        // SetActive(false) hides the GameObject and everything under it; the layout group skips hidden rows.
        gameObject.SetActive(_upgrades.IsAvailable(_upgrade));
    }

    /// <summary>
    /// Puts the picture into the row. The picture never changes, so this runs once, from Bind.
    /// </summary>
    /// <param name="icon">The picture from the data asset. It is null when the asset has none.</param>
    private void ShowIcon(Sprite icon)
    {
        // Guard: the Icon Image slot on the row prefab is empty. Skip the picture instead of crashing.
        if (_iconImage == null)
        {
            return;
        }

        _iconImage.sprite = icon;

        // An Image without a picture draws a plain white square. Hide it when the asset has no icon.
        _iconImage.enabled = icon != null;
    }

    #endregion
}