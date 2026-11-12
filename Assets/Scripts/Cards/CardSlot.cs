using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One place in the card album. It sits on top of a "?" slot of the album picture and shows its card
/// once the player owns it. Until then it shows nothing, so the "?" underneath stays visible.
/// </summary>
[RequireComponent(typeof(Image))]
public class CardSlot : MonoBehaviour
{
    #region Serialized Fields

    // The collection that knows which cards the player owns.
    [SerializeField] private CardCollection _collection;

    // The card that belongs in this slot.
    [SerializeField] private CatCard _card;

    #endregion

    #region Private Fields

    // The picture on this same object. Found in Awake.
    private Image _image;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake the first time the object is switched on, before OnEnable.
    /// </summary>
    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    /// <summary>
    /// Unity calls OnEnable every time the object is switched on. The album panel is switched on each time
    /// the player opens it, so the slot checks its card at exactly the moment it is about to be seen.
    /// </summary>
    private void OnEnable()
    {
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Shows the card if the player owns it, and nothing if not.
    /// </summary>
    private void Refresh()
    {
        // Guard: something is not dragged in on the Inspector.
        if (_collection == null || _card == null)
        {
            _image.enabled = false;
            return;
        }

        _image.sprite = _card.Picture;

        // "enabled" switches only the picture off, not the whole object, so OnEnable still runs next time.
        _image.enabled = _collection.IsOwned(_card);
    }

    #endregion
}