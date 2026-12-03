using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The pause menu in the main scene. The Pause button on the bottom bar or the Escape key opens it; it stops game time
/// and offers Resume, Settings, Quit to Main Menu and Quit to Desktop. The X button, Resume and the Escape key close it.
/// When a screen (City Map, Cat Tree, Cat Cards) is open, Escape closes that screen instead of opening the pause menu.
/// Settings opens the same volume screen as the main menu, on top of the pause menu; its close button (or Escape)
/// goes back to the pause menu.
/// Opening the pause menu first closes any open screen (City Map, Cat Tree, Cat Cards), so the two never stack,
/// and the pause panel covers the whole screen, so nothing behind it can be clicked while the game is paused.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    #region Serialized Fields

    [Header("Bottom bar")]
    // The button that opens the pause menu.
    [SerializeField] private Button _pauseButton;

    [Header("Pause panel")]
    // The full-screen panel holding the pause menu. Hidden until the game is paused.
    [SerializeField] private GameObject _pausePanel;

    // The X in the top right corner.
    [SerializeField] private Button _closeButton;

    [SerializeField] private Button _resumeButton;

    [SerializeField] private Button _settingsButton;

    [SerializeField] private Button _quitToMenuButton;

    [SerializeField] private Button _quitToDesktopButton;

    [Header("Settings")]
    // The volume screen, the same layout as the main menu's. Shown on top of the pause panel.
    [SerializeField] private GameObject _settingsPanel;

    // The button on the volume screen that goes back to the pause menu.
    [SerializeField] private Button _settingsCloseButton;
    
    [Header("HUD")]
    // The gear button on the HUD. Opens the volume screen straight away, without showing the pause menu first. Optional.
    [SerializeField] private Button _hudSettingsButton;

    [Header("Other screens")]
    // Closed when the game is paused, so a screen and the pause menu are never open together. Optional.
    [SerializeField] private ScreenSwitcher _screens;

    [Header("Scenes")]
    // The main menu's scene name. It must be in Build Settings for SceneManager.LoadScene to find it.
    [SerializeField] private string _mainMenuSceneName = "scn_MainMenu";

    #endregion

    #region Private Fields

    // The time scale from before the game was paused, put back on resume (1 unless something else changed it).
    private float _timeScaleBeforePause = 1f;

    // Whether a ScreenSwitcher screen was open at the end of the last frame. See Update.
    private bool _wasScreenOpenLastFrame;

    // True while the volume screen is open because the HUD's gear button opened it.
    // Closing it then goes back to the game instead of back to the pause menu.
    private bool _settingsOpenedFromHud;

    #endregion

    #region Properties

    // True while the pause menu is open.
    public bool IsPaused => _pausePanel != null && _pausePanel.activeSelf;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Connects every button. Optional buttons left empty in the Inspector are skipped.
    /// </summary>
    private void OnEnable()
    {
        AddListener(_pauseButton, Pause);
        AddListener(_closeButton, Resume);
        AddListener(_resumeButton, Resume);
        AddListener(_settingsButton, OpenSettings);
        AddListener(_settingsCloseButton, CloseSettings);
        AddListener(_quitToMenuButton, QuitToMainMenu);
        AddListener(_quitToDesktopButton, QuitToDesktop);
        AddListener(_hudSettingsButton, OpenSettingsFromHud);
    }

    /// <summary>
    /// Disconnects every button, so a disabled menu never reacts.
    /// </summary>
    private void OnDisable()
    {
        RemoveListener(_pauseButton, Pause);
        RemoveListener(_closeButton, Resume);
        RemoveListener(_resumeButton, Resume);
        RemoveListener(_settingsButton, OpenSettings);
        RemoveListener(_settingsCloseButton, CloseSettings);
        RemoveListener(_quitToMenuButton, QuitToMainMenu);
        RemoveListener(_quitToDesktopButton, QuitToDesktop);
        RemoveListener(_hudSettingsButton, OpenSettingsFromHud);
    }

    /// <summary>
    /// Starts with both panels hidden, whatever state they were saved in.
    /// </summary>
    private void Start()
    {
        SetVisible(_settingsPanel, false);
        SetVisible(_pausePanel, false);
    }

    /// <summary>
    /// Escape toggles the pause menu. While it is open, Escape closes the top window: the volume screen first,
    /// then the pause menu. While it is closed, Escape opens it, unless a screen (City Map, Cat Tree, Cat Cards)
    /// is open: then the Escape belongs to ScreenSwitcher, which closes that screen.
    /// </summary>
    private void Update()
    {
        // Guard: no keyboard, or Escape was not pressed this frame.
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        if (!IsPaused)
        {
            // Read the screen state from the end of the last frame, not now: ScreenSwitcher may already have closed
            // its screen this frame (Unity does not promise which Update runs first), and that Escape must not also pause.
            if (_wasScreenOpenLastFrame)
            {
                return;
            }

            Pause();
            return;
        }

        if (_settingsPanel != null && _settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        Resume();
    }

    /// <summary>
    /// Records whether a screen is open once every Update has run, for the next frame's Escape check.
    /// </summary>
    private void LateUpdate()
    {
        _wasScreenOpenLastFrame = _screens != null && _screens.IsScreenOpen;
    }

    /// <summary>
    /// Puts time back if this object goes away while paused (leaving Play mode, or a scene load from elsewhere).
    /// </summary>
    private void OnDestroy()
    {
        if (IsPaused)
        {
            Time.timeScale = _timeScaleBeforePause;
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Opens the pause menu and stops game time. Time.timeScale 0 stops everything that uses Time.deltaTime:
    /// helper production, cats, the golden cat timer, hearts and floating text. UI buttons still work.
    /// </summary>
    public void Pause()
    {
        // Guard: already paused, so the time scale saved before the first pause is kept.
        if (IsPaused)
        {
            return;
        }

        if (_screens != null)
        {
            _screens.Close();
        }

        _timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;

        SetVisible(_settingsPanel, false);
        SetVisible(_pausePanel, true);
    }

    /// <summary>
    /// Closes the pause menu (and the volume screen, if open) and starts game time again.
    /// </summary>
    public void Resume()
    {
        // Guard: not paused, so there is no saved time scale to put back.
        if (!IsPaused)
        {
            return;
        }

        // Whatever opened the volume screen, it is closed now.
        _settingsOpenedFromHud = false;

        SetVisible(_settingsPanel, false);
        SetVisible(_pausePanel, false);
        Time.timeScale = _timeScaleBeforePause;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Shows the volume screen on top of the pause menu.
    /// </summary>
    private void OpenSettings()
    {
        SetVisible(_settingsPanel, true);
    }

    /// <summary>
    /// Hides the volume screen, back to the pause menu.
    /// </summary>
    /// <summary>
    /// Called by the gear button on the HUD. Pauses the game and shows the volume screen straight away.
    /// The pause panel is open underneath, hidden by the volume screen, so the game counts as paused.
    /// </summary>
    private void OpenSettingsFromHud()
    {
        // Guard: the pause menu is already open. From there, its own Settings button is the way in.
        if (IsPaused)
        {
            return;
        }

        // Pause stops game time, closes any open screen and shows the pause panel.
        Pause();

        _settingsOpenedFromHud = true;
        SetVisible(_settingsPanel, true);
    }

    /// <summary>
    /// Hides the volume screen. Opened from the pause menu, it goes back to the pause menu.
    /// Opened from the HUD's gear button, it goes back to the game.
    /// </summary>
    private void CloseSettings()
    {
        if (_settingsOpenedFromHud)
        {
            // Resume hides both panels and starts game time again.
            Resume();
            return;
        }

        SetVisible(_settingsPanel, false);
    }
    /// <summary>
    /// Loads the main menu. Time is put back to normal first: Time.timeScale survives a scene load,
    /// and a main menu loaded at 0 would stay frozen.
    /// </summary>
    private void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    /// <summary>
    /// Closes the game. Like the main menu's Quit button, it only closes in a build; in the Editor it logs instead.
    /// </summary>
    private void QuitToDesktop()
    {
        Debug.Log("Quit to Desktop clicked (the game only closes in a build).");
        Application.Quit();
    }

    /// <summary>
    /// Connects a button to a method, if the button is assigned.
    /// </summary>
    /// <param name="button">The button, or null.</param>
    /// <param name="action">The method to call on click.</param>
    private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
    }

    /// <summary>
    /// Disconnects a button from a method, if the button is assigned.
    /// </summary>
    /// <param name="button">The button, or null.</param>
    /// <param name="action">The method that was connected.</param>
    private static void RemoveListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.RemoveListener(action);
        }
    }

    /// <summary>
    /// Shows or hides a panel, if it is assigned.
    /// </summary>
    /// <param name="panel">The panel, or null.</param>
    /// <param name="visible">True to show it.</param>
    private static void SetVisible(GameObject panel, bool visible)
    {
        if (panel != null)
        {
            panel.SetActive(visible);
        }
    }

    #endregion
}
