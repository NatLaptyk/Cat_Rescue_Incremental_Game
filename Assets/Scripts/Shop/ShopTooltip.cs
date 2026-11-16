using TMPro;
using UnityEngine;

/// <summary>
/// The small box that appears next to a shop icon while the mouse is over it: name, description and price.
/// There is one tooltip for the whole icon bar. The icon under the mouse tells it what to say and where to stand.
/// </summary>
public class ShopTooltip : MonoBehaviour
{
    #region Serialized Fields

    // The box that is switched on and off: a child object with the background and the three texts.
    [SerializeField] private RectTransform _box;

    // Shows the name of the helper or upgrade.
    [SerializeField] private TMP_Text _nameText;

    // Shows what it does.
    [SerializeField] private TMP_Text _descriptionText;

    // Shows what it costs.
    [SerializeField] private TMP_Text _priceText;

    // The gap between the icon and the box, in canvas units.
    [SerializeField] private float _gap = 12f;

    #endregion

    #region Private Fields

    // The icon the box is showing for right now. It is null while the box is hidden.
    private RectTransform _currentIcon;

    // Room for the four corners of the box. It is made once and reused, so a hover never creates a new array.
    private readonly Vector3[] _corners = new Vector3[4];

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Sets the box up and hides it until an icon asks for it.
    /// </summary>
    private void Awake()
    {
        // The pivot is the point of the box that "position" moves. (0, 1) is its top-left corner.
        _box.pivot = new Vector2(0f, 1f);

        _box.gameObject.SetActive(false);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Shows the box next to an icon, with the three texts filled in.
    /// </summary>
    /// <param name="icon">The icon the mouse is over.</param>
    /// <param name="title">The name of the helper or upgrade.</param>
    /// <param name="description">What it does.</param>
    /// <param name="price">What it costs, already written as text.</param>
    public void Show(RectTransform icon, string title, string description, string price)
    {
        _currentIcon = icon;

        _nameText.text = title;
        _descriptionText.text = description;
        _priceText.text = price;

        _box.gameObject.SetActive(true);
        PlaceNextTo(icon);
    }

    /// <summary>
    /// Hides the box, but only if it is still showing for the icon that asks.
    /// </summary>
    /// <param name="icon">The icon the mouse just left.</param>
    public void Hide(RectTransform icon)
    {
        // Guard: the box has already moved on to another icon. Leave it alone.
        if (_currentIcon != icon)
        {
            return;
        }

        _currentIcon = null;
        _box.gameObject.SetActive(false);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Puts the top-left corner of the box to the right of the icon, level with the top of the icon.
    /// </summary>
    /// <param name="icon">The icon to stand next to.</param>
    private void PlaceNextTo(RectTransform icon)
    {
        // rect is the icon's rectangle measured from its own pivot: xMax is its right edge, yMax its top edge.
        Vector3 besideIcon = new Vector3(icon.rect.xMax + _gap, icon.rect.yMax, 0f);

        // TransformPoint turns a point measured from the icon into a position on the screen.
        _box.position = icon.TransformPoint(besideIcon);

        KeepOnScreen();
    }

    /// <summary>
    /// Lifts the box if its bottom edge hangs below the screen. That happens for the lowest icons on the bar.
    /// </summary>
    private void KeepOnScreen()
    {
        // GetWorldCorners fills the array with the four corners of the box. Corner 0 is the bottom-left one.
        // On a Screen Space - Overlay canvas these positions are in screen pixels, and y = 0 is the bottom of the screen.
        _box.GetWorldCorners(_corners);

        float bottom = _corners[0].y;

        // Guard: the whole box is on the screen.
        if (bottom >= 0f)
        {
            return;
        }

        // The bottom is a negative number here, so subtracting it moves the box up by that much.
        _box.position -= new Vector3(0f, bottom, 0f);
    }

    #endregion
}