using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The main menu: Play loads the game scene, Settings opens the settings panel, Quit closes the game.
/// </summary>
public class MainMenu : MonoBehaviour
{
    #region Serialized Fields

    [Header("Buttons")]
    // Starts the game.
    [SerializeField] private Button _playButton;

    // Opens the settings panel.
    [SerializeField] private Button _settingsButton;

    // Closes the game.
    [SerializeField] private Button _quitButton;

    // The X on the settings panel.
    [SerializeField] private Button _settingsCloseButton;

    [Header("Settings")]
    // The settings panel, hidden until the Settings button is clicked.
    [SerializeField] private GameObject _settingsPanel;

    [Header("Game")]
    // The exact name of the game scene, as it appears in the Scene List.
    [SerializeField] private string _gameSceneName = "MainScene";

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the buttons.
    /// </summary>
    private void OnEnable()
    {
        _playButton.onClick.AddListener(OnPlayClicked);
        _settingsButton.onClick.AddListener(OnSettingsClicked);
        _quitButton.onClick.AddListener(OnQuitClicked);
        _settingsCloseButton.onClick.AddListener(OnSettingsCloseClicked);
    }

    /// <summary>
    /// Stops listening.
    /// </summary>
    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(OnPlayClicked);
        _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        _quitButton.onClick.RemoveListener(OnQuitClicked);
        _settingsCloseButton.onClick.RemoveListener(OnSettingsCloseClicked);
    }

    /// <summary>
    /// The menu starts with the settings panel closed, even if it was left open in the editor.
    /// </summary>
    private void Start()
    {
        _settingsPanel.SetActive(false);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the Play button. Leaves the menu scene and loads the game scene.
    /// </summary>
    private void OnPlayClicked()
    {
        // The scene must be in the Scene List (File > Build Profiles), or this line logs an error.
        SceneManager.LoadScene(_gameSceneName);
    }

    /// <summary>
    /// Called by the Settings button.
    /// </summary>
    private void OnSettingsClicked()
    {
        _settingsPanel.SetActive(true);
    }

    /// <summary>
    /// Called by the X on the settings panel.
    /// </summary>
    private void OnSettingsCloseClicked()
    {
        _settingsPanel.SetActive(false);
    }

    /// <summary>
    /// Called by the Quit button.
    /// </summary>
    private void OnQuitClicked()
    {
        // Application.Quit closes a built game. In the editor it does nothing, so log a line to show the click worked.
        Debug.Log("Quit clicked (the game only closes in a build).");
        Application.Quit();
    }

    #endregion
}
