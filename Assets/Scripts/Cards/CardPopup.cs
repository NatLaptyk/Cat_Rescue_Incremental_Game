using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a new cat card in the middle of the screen: the card grows in, stays a moment,
/// then flies to the Cat Cards button and shrinks away, to show where it went.
/// It listens to the collection, so it appears whenever a card is added, whoever added it.
/// </summary>
public class CardPopup : MonoBehaviour
{
    #region Serialized Fields

    // The collection whose new cards we show.
    [SerializeField] private CardCollection _collection;

    // The object that is switched on and off, grows and flies: the card with its text.
    [SerializeField] private RectTransform _card;

    // The picture on the card object.
    [SerializeField] private Image _picture;

    // The text above the card.
    [SerializeField] private TMP_Text _nameText;

    // Where the card flies to at the end: the Cat Cards button on the bottom bar.
    [SerializeField] private RectTransform _flyTarget;

    // How long the card takes to grow to full size, in seconds.
    [SerializeField] private float _growSeconds = 0.25f;

    // How long the card stays at full size, in seconds.
    [SerializeField] private float _holdSeconds = 2.5f;

    // How long the flight to the button takes, in seconds.
    [SerializeField] private float _flySeconds = 0.6f;

    // How small the card is when it arrives at the button. 0.15 is 15% of its full size.
    [SerializeField] private float _endScale = 0.15f;

    #endregion

    #region Private Fields

    // Where the card stands while it is shown, measured from its parent. Remembered in Awake from the scene.
    private Vector3 _restPosition;

    // Where the flight starts, as a position on the screen.
    private Vector3 _flyStart;

    // Seconds since the card appeared.
    private float _time;

    // True while a card is on the screen.
    private bool _isShowing;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Remembers where the card stands and hides it.
    /// </summary>
    private void Awake()
    {
        // localPosition is the position measured from the parent.
        _restPosition = _card.localPosition;

        _card.gameObject.SetActive(false);
    }

    /// <summary>
    /// Starts listening to the collection.
    /// </summary>
    private void OnEnable()
    {
        _collection.CardAdded += Show;
    }

    /// <summary>
    /// Stops listening, so a disabled pop-up is never called.
    /// </summary>
    private void OnDisable()
    {
        _collection.CardAdded -= Show;
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickPopup();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the collection's CardAdded event. Puts the card's picture and name up and starts the show.
    /// </summary>
    /// <param name="card">The card the player just got.</param>
    private void Show(CatCard card)
    {
        _picture.sprite = card.Picture;

        // "\n" starts a new line inside a text.
        _nameText.text = $"New cat card!\n{card.CatName}";

        // Back to the middle of the screen, at size zero, so it can grow in.
        _card.localPosition = _restPosition;
        _card.localScale = Vector3.zero;
        _card.gameObject.SetActive(true);

        // position is where the card is on the screen. The flight starts from here later.
        _flyStart = _card.position;

        _time = 0f;
        _isShowing = true;
    }

    /// <summary>
    /// Runs the three parts of the show one after another, by the clock: grow, hold, fly.
    /// </summary>
    private void TickPopup()
    {
        // Guard: no card is on the screen.
        if (!_isShowing)
        {
            return;
        }

        _time += Time.deltaTime;

        // Part 1: the first Grow Seconds.
        if (_time < _growSeconds)
        {
            Grow();
            return;
        }

        // Part 2: the next Hold Seconds.
        if (_time < _growSeconds + _holdSeconds)
        {
            _card.localScale = Vector3.one;
            return;
        }

        // Part 3: the last Fly Seconds.
        if (_time < _growSeconds + _holdSeconds + _flySeconds)
        {
            Fly();
            return;
        }

        // The show is over.
        _isShowing = false;
        _card.gameObject.SetActive(false);
    }

    /// <summary>
    /// Scales the card up from nothing to full size.
    /// </summary>
    private void Grow()
    {
        // How much of the growing is done: 0 at the start, 1 at the end.
        float progress = _time / _growSeconds;

        // Vector3.one is (1, 1, 1), which is full size. Lerp gives the size that far along from zero to full.
        _card.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, progress);
    }

    /// <summary>
    /// Moves the card toward the Cat Cards button and shrinks it on the way.
    /// </summary>
    private void Fly()
    {
        // How much of the flight is done: 0 at the start, 1 at the end.
        float progress = (_time - _growSeconds - _holdSeconds) / _flySeconds;

        // The same Lerp as the cat's leap: a point on the line from the start to the button.
        _card.position = Vector3.Lerp(_flyStart, _flyTarget.position, progress);

        // And a size on the way from full size to the small end size.
        _card.localScale = Vector3.Lerp(Vector3.one, Vector3.one * _endScale, progress);
    }

    #endregion
}