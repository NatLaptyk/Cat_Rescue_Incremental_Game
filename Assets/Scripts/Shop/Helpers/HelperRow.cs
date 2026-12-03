using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// One line of the shop: name, rate, owned, cost and a Hire button, for one helper.
/// Rows are spawned from a prefab at runtime, so they cannot be wired in the Inspector;
/// HelperListUI hands each row its manager and state through Bind().
/// Affordability is checked every frame; the texts are rebuilt only when the manager raises Changed.
/// </summary>

public class HelperRow : MonoBehaviour
{
    #region Serialized Fields

    // The texts inside the row prefab. Goes on the prefab, not in the scene.
    [SerializeField] private TMP_Text _nameText;

    // Cats per second per copy.
    [SerializeField] private TMP_Text _rateText;

    // The cost of the next copy.
    [SerializeField] private TMP_Text _costText;

    // The number of copies owned.
    [SerializeField] private TMP_Text _ownedText;

    // The Hire button.
    [SerializeField] private Button _buyButton;

    // The helper's picture, the same one the icon bar shows.
    [SerializeField] private Image _iconImage;

    #endregion

    #region Private Fields

    // Given to us by Bind(); not in the Inspector because it only exists at runtime.
    private HelperManager _manager;

    // The one helper this row shows.
    private HelperState _helper;

    #endregion
    
    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame. 
    /// It only delegates; the logic lives in UpdateAffordability.
    /// </summary>
    private void Update() 
    {
        UpdateAffordability();
    }

    /// <summary>
    /// Unity calls OnDestroy when the row is removed. 
    /// We unsubscribe here, otherwise the manager would
    /// keep calling Refresh on a destroyed row and Unity would throw a MissingReferenceException.
    /// </summary>
    private void OnDestroy() 
    {
        // Guard: a row that was never bound has no manager to unsubscribe from.
       if (_manager !=null)
        {
            _manager.Changed -= Refresh;
        }

        _buyButton.onClick.RemoveListener(OnBuyClicked);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Connects this row to one helper. Called once by HelperListUI right after the row is spawned.
    /// </summary>
    /// <param name="manager">The manager that owns the helper and handles buying.</param>
    /// <param name="helper">The helper this row shows.</param>
    public void Bind(HelperManager manager, HelperState helper)
    {
        _manager = manager;
        _helper = helper;
        ShowIcon(helper.Definition.Icon);

        // onClick is the same list you see as On Click () in the Inspector; AddListener adds a method to it from code.
        _buyButton.onClick.AddListener(OnBuyClicked);

        // "+=" on an event subscribes: from now on, every time the manager raises Changed, Refresh runs.
        _manager.Changed += Refresh;

        // Show the starting numbers right away instead of waiting for the first purchase.
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Greys the Hire button out when the player cannot afford the next copy. Polled every frame because Love changes every frame.
    /// </summary>
    private void UpdateAffordability()
    {
        // Guard: the row is not bound yet (for example the template sitting in the scene before it became a prefab).
        if (_helper == null)
        {
            return;
        }

        _buyButton.interactable = _manager.CanAfford(_helper);
    }

    /// <summary>
    /// Runs when the Hire button is clicked. The manager decides whether the purchase goes through.
    /// </summary>
    private void OnBuyClicked()
    {
        _manager.TryBuy(_helper);
    }

    /// <summary>
    /// Rewrites the four texts from the current state. ":0.##" shows up to two decimals; ":N0" adds thousands separators.
    /// </summary>
    private void Refresh()
    {
        _nameText.text = _helper.Definition.DisplayName;
        // One copy's rate, which is what "each" promises. The HUD shows the total for all helpers together.
        _rateText.text = $"{NumberFormatter.Format(_helper.CatsPerSecondEach, 1)} cats/s";
        // The owned text shows the number of copies and the total multiplier from milestones and upgrades.
        _ownedText.text = $"{_helper.Owned} (x{_helper.TotalMultiplier:0.#})";
        _costText.text = $"{NumberFormatter.Format(_helper.NextCost)} Love";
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