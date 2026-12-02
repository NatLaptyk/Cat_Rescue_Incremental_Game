using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Slides a UI panel off the left edge of the screen and back.
/// Where the panel sits in the editor is its "open" position; "closed" is one panel-width to the left.
/// The panel is never switched off, so everything inside it keeps working while it is hidden.
/// </summary>
public class SlidingPanel : MonoBehaviour
{
    #region Serialized Fields

    // The panel to move. Usually the RectTransform of this same object.
    [SerializeField] private RectTransform _panel;

    // Optional: a button that slides the panel in (for example on the icon bar).
    [SerializeField] private Button _openButton;

    // Optional: a button that slides the panel away (for example an arrow on the panel).
    [SerializeField] private Button _closeButton;

    // Optional: an object shown only while the panel is away (the icon bar).
    [SerializeField] private GameObject _shownWhileClosed;

    // How fast the panel slides, in canvas units per second. A 600-wide panel at 2400 takes a quarter of a second.
    [SerializeField] private float _slideSpeed = 2400f;

    // Whether the panel is on screen when the game starts.
    [SerializeField] private bool _startOpen;

    #endregion

    #region Private Fields

    // The panel's x position when it is open: where you placed it in the editor.
    private float _openX;

    // The x position the panel is sliding toward right now.
    private float _targetX;

    // Whether the panel is open (or on its way to open).
    private bool _isOpen;

    #endregion

    #region Properties

    /// <summary>
    /// True while the panel is open or sliding open.
    /// </summary>
    public bool IsOpen => _isOpen;

    /// <summary>
    /// The panel's x position when it is hidden: its own width to the left of the open position.
    /// </summary>
    private float ClosedX => _openX - _panel.rect.width;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Remembers where the panel sits when it is open.
    /// </summary>
    private void Awake()
    {
        _openX = _panel.anchoredPosition.x;
    }

    /// <summary>
    /// Starts listening to the buttons that were assigned.
    /// </summary>
    private void OnEnable()
    {
        // Guard: both buttons are optional.
        if (_openButton != null)
        {
            _openButton.onClick.AddListener(Open);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
        }
    }

    /// <summary>
    /// Stops listening.
    /// </summary>
    private void OnDisable()
    {
        if (_openButton != null)
        {
            _openButton.onClick.RemoveListener(Open);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    /// <summary>
    /// Puts the panel in its starting state at once, with no sliding.
    /// </summary>
    private void Start()
    {
        SetOpen(_startOpen);

        // Jump straight to the target, so the game does not begin with a slide.
        Vector2 position = _panel.anchoredPosition;
        position.x = _targetX;
        _panel.anchoredPosition = position;
    }

    /// <summary>
    /// Unity calls Update once per frame. Moves the panel a step toward its target.
    /// </summary>
    private void Update()
    {
        Slide();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Slides the panel onto the screen.
    /// </summary>
    public void Open()
    {
        SetOpen(true);
    }

    /// <summary>
    /// Slides the panel off the screen.
    /// </summary>
    public void Close()
    {
        SetOpen(false);
    }

    /// <summary>
    /// Opens the panel if it is closed, closes it if it is open.
    /// </summary>
    public void Toggle()
    {
        // "!" means "not": the opposite of what it is now.
        SetOpen(!_isOpen);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Chooses where the panel should go and shows or hides the companion object.
    /// </summary>
    /// <param name="open">True to slide in, false to slide away.</param>
    private void SetOpen(bool open)
    {
        _isOpen = open;

        if (open)
        {
            _targetX = _openX;
        }
        else
        {
            _targetX = ClosedX;
        }

        // Guard: nothing to show while closed.
        if (_shownWhileClosed == null)
        {
            return;
        }

        // The icon bar is visible exactly when the panel is not open.
        _shownWhileClosed.SetActive(!open);
    }

    /// <summary>
    /// Moves the panel one frame's worth toward its target and stops exactly on it.
    /// </summary>
    private void Slide()
    {
        // anchoredPosition is the panel's position relative to its anchors (here: the left edge of the screen).
        Vector2 position = _panel.anchoredPosition;

        // Guard: already there. Mathf.Approximately compares decimals safely.
        if (Mathf.Approximately(position.x, _targetX))
        {
            return;
        }

        // MoveTowards steps at most (speed x deltaTime) toward the target and never overshoots it.
        position.x = Mathf.MoveTowards(position.x, _targetX, _slideSpeed * Time.deltaTime);

        // Vector2 is a struct, like Color: change the copy, then put it back.
        _panel.anchoredPosition = position;
    }

    #endregion
}

