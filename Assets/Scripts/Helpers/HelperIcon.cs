using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One helper on the icon bar: just its picture. Dimmed while the player cannot afford the next copy,
/// full colour when they can; clicking it hires one. The small version of HelperRow.
/// </summary>
public class HelperIcon : MonoBehaviour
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
    public void Bind(HelperManager manager, HelperState helper)
    {
        _manager = manager;
        _helper = helper;

        // The picture comes from the helper's data asset.
        _iconImage.sprite = helper.Definition.Icon;

        _button.onClick.AddListener(OnClicked);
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
    }

    #endregion
}
