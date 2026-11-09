using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Opens and closes the full-screen panels from the bottom bar: the city map, the Cat Tree and the cat cards.
/// Only one panel is open at a time. Clicking the open panel's button again, any close button,
/// or Esc goes back to the neighbourhood.
/// </summary>
public class ScreenSwitcher : MonoBehaviour
{
    #region Serialized Fields

    [Header("Panels")]
    // The Montréal map panel.
    [SerializeField] private GameObject _cityMapPanel;

    // The Cat Tree panel (a placeholder for now).
    [SerializeField] private GameObject _catTreePanel;

    // The cat cards panel (a placeholder for now).
    [SerializeField] private GameObject _catCardsPanel;

    [Header("Bottom bar buttons")]
    // Opens and closes the city map.
    [SerializeField] private Button _mapButton;

    // Opens and closes the Cat Tree.
    [SerializeField] private Button _catTreeButton;

    // Opens and closes the cat cards.
    [SerializeField] private Button _catCardsButton;

    [Header("Close buttons")]
    // Every X button on every panel. They all do the same thing: go back to the neighbourhood.
    [SerializeField] private Button[] _closeButtons;

    [Header("Button colours")]
    // Colour of a bottom bar button whose panel is closed.
    [SerializeField] private Color _normalColor = Color.white;

    // Colour of the bottom bar button whose panel is open, so the player sees where they are.
    [SerializeField] private Color _activeColor = new Color(1f, 0.85f, 0.4f);

    #endregion

    #region Private Fields

    // Which panel is open right now.
    private GameScreen _current = GameScreen.None;

    #endregion

    #region Properties

    /// <summary>
    /// Which panel is open right now.
    /// </summary>
    public GameScreen Current => _current;

    /// <summary>
    /// True while any panel covers the neighbourhood.
    /// </summary>
    public bool IsScreenOpen => _current != GameScreen.None;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the buttons. AddListener is the code version of the OnClick list in the Inspector.
    /// </summary>
    private void OnEnable()
    {
        _mapButton.onClick.AddListener(OnMapClicked);
        _catTreeButton.onClick.AddListener(OnCatTreeClicked);
        _catCardsButton.onClick.AddListener(OnCatCardsClicked);

        // One loop wires every close button, however many panels there are.
        foreach (Button closeButton in _closeButtons)
        {
            closeButton.onClick.AddListener(Close);
        }
    }

    /// <summary>
    /// Stops listening, so a disabled switcher is never called.
    /// </summary>
    private void OnDisable()
    {
        _mapButton.onClick.RemoveListener(OnMapClicked);
        _catTreeButton.onClick.RemoveListener(OnCatTreeClicked);
        _catCardsButton.onClick.RemoveListener(OnCatCardsClicked);

        foreach (Button closeButton in _closeButtons)
        {
            closeButton.onClick.RemoveListener(Close);
        }
    }

    /// <summary>
    /// The game starts in the neighbourhood with every panel closed,
    /// even if a panel was left switched on in the editor.
    /// </summary>
    private void Start()
    {
        Show(GameScreen.None);
    }

    /// <summary>
    /// Esc closes whatever panel is open.
    /// </summary>
    private void Update()
    {
        // Guard: no keyboard plugged in.
        if (Keyboard.current == null)
        {
            return;
        }

        // Guard: nothing is open, so Esc has nothing to close here.
        if (!IsScreenOpen)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Opens one panel and closes all the others. GameScreen.None closes them all.
    /// </summary>
    /// <param name="screen">The screen to show.</param>
    public void Show(GameScreen screen)
    {
        _current = screen;

        // Each panel is on only if it is the one asked for.
        SetPanel(_cityMapPanel, screen == GameScreen.CityMap);
        SetPanel(_catTreePanel, screen == GameScreen.CatTree);
        SetPanel(_catCardsPanel, screen == GameScreen.CatCards);

        // Light up the button of the open panel, dim the rest.
        SetButtonColour(_mapButton, screen == GameScreen.CityMap);
        SetButtonColour(_catTreeButton, screen == GameScreen.CatTree);
        SetButtonColour(_catCardsButton, screen == GameScreen.CatCards);
    }

    /// <summary>
    /// Opens a panel, or closes it if it is already open. This is what the bottom bar buttons do.
    /// </summary>
    /// <param name="screen">The screen whose button was clicked.</param>
    public void Toggle(GameScreen screen)
    {
        // Guard: clicking the button of the open panel closes it.
        if (_current == screen)
        {
            Close();
            return;
        }

        Show(screen);
    }

    /// <summary>
    /// Closes every panel and goes back to the neighbourhood.
    /// </summary>
    public void Close()
    {
        Show(GameScreen.None);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the Map button.
    /// </summary>
    private void OnMapClicked()
    {
        Toggle(GameScreen.CityMap);
    }

    /// <summary>
    /// Called by the Cat Tree button.
    /// </summary>
    private void OnCatTreeClicked()
    {
        Toggle(GameScreen.CatTree);
    }

    /// <summary>
    /// Called by the Cat Cards button.
    /// </summary>
    private void OnCatCardsClicked()
    {
        Toggle(GameScreen.CatCards);
    }

    /// <summary>
    /// Turns a panel on or off.
    /// </summary>
    /// <param name="panel">The panel's GameObject.</param>
    /// <param name="visible">True to show it, false to hide it.</param>
    private void SetPanel(GameObject panel, bool visible)
    {
        // Guard: that panel is not built yet. Skip it instead of crashing.
        if (panel == null)
        {
            return;
        }

        panel.SetActive(visible);
    }

    /// <summary>
    /// Colours a bottom bar button: highlighted if its panel is open, normal if not.
    /// </summary>
    /// <param name="button">The bottom bar button.</param>
    /// <param name="active">True if its panel is the open one.</param>
    private void SetButtonColour(Button button, bool active)
    {
        // Guard: no button assigned.
        if (button == null)
        {
            return;
        }

        // button.image is the Image the button draws (Alex's icon). Its colour tints the picture.
        // "a ? b : c" means "if a, then b, otherwise c".
        button.image.color = active ? _activeColor : _normalColor;
    }

    #endregion
}