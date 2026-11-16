using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One helper on the icon bar: just its picture. Dimmed while the player cannot afford the next copy,
/// full colour when they can; clicking it hires one. While the mouse is over it, the tooltip shows
/// the helper's name, description and price. The small version of HelperRow.
/// IPointerEnterHandler and IPointerExitHandler are two promises to Unity's UI:
/// "call my OnPointerEnter when the mouse comes over me, and my OnPointerExit when it leaves".
/// </summary>
public class HelperIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    #region Serialized Fields

    // The picture. It is also the Button's Target Graphic, so the Button can tint it.
    [SerializeField] private Image _iconImage;

    // The button on this same object.
    [SerializeField] private Button _button;

    #endregion

    #region Private Fields

    // Given to us by Bind(); they only exist at runtime.
    private HelperManager _manager;

    // The one helper this icon shows.
    private HelperState _helper;

    // The tooltip box shared by every icon on the bar.
    private ShopTooltip _tooltip;

    // True while the mouse is over this icon.
    private bool _isHovered;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        UpdateAffordability();
    }

    /// <summary>
    /// Unity calls OnDisable when the icon is switched off, for example when the icon bar hides.
    /// A switched-off icon never gets OnPointerExit, so the tooltip is put away here.
    /// </summary>
    private void OnDisable()
    {
        HideTooltip();
    }

    /// <summary>
    /// Unity calls OnDestroy when the icon is removed. Stops listening to the click.
    /// </summary>
    private void OnDestroy()
    {
        _button.onClick.RemoveListener(OnClicked);
    }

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
        _tooltip = tooltip;

        // The picture comes from the helper's data asset.
        _iconImage.sprite = helper.Definition.Icon;

        _button.onClick.AddListener(OnClicked);
    }

    /// <summary>
    /// Unity's UI calls this when the mouse moves onto the icon.
    /// </summary>
    /// <param name="eventData">Details about the mouse. Not needed here.</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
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
    /// Dims the icon when the player cannot afford the next copy. Polled every frame because Love changes every frame.
    /// </summary>
    private void UpdateAffordability()
    {
        // Guard: the icon is not bound yet.
        if (_helper == null)
        {
            return;
        }

        // A Button that is not interactable shows its Disabled Color and ignores clicks.
        _button.interactable = _manager.CanAfford(_helper);
    }

    /// <summary>
    /// Runs when the icon is clicked. The manager decides whether the purchase goes through.
    /// </summary>
    private void OnClicked()
    {
        _manager.TryBuy(_helper);

        // The next copy costs more than the one just bought. If the tooltip is open, write the new price into it.
        if (_isHovered)
        {
            ShowTooltip();
        }
    }

    /// <summary>
    /// Fills the tooltip with this helper's name, description and the price of the next copy.
    /// </summary>
    private void ShowTooltip()
    {
        // Guard: no tooltip was handed over, or the icon is not bound yet.
        if (_tooltip == null || _helper == null)
        {
            return;
        }

        string price = $"{NumberFormatter.Format(_helper.NextCost)} Love";

        // Every UI picture knows its own rectangle on the screen: rectTransform. The picture is on this same object,
        // so its rectangle is the icon's rectangle.
        _tooltip.Show(_iconImage.rectTransform, _helper.Definition.DisplayName, _helper.Definition.Description, price);
    }

    /// <summary>
    /// Puts the tooltip away if it is showing for this icon.
    /// </summary>
    private void HideTooltip()
    {
        _isHovered = false;

        // Guard: no tooltip was handed over. A destroyed object also counts as null in Unity.
        if (_tooltip == null)
        {
            return;
        }

        _tooltip.Hide(_iconImage.rectTransform);
    }

    #endregion
}