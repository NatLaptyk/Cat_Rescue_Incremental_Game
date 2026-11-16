using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One neighbourhood on the Montréal map. Shows its name, a lock and fog while it is locked,
/// and a "You are here" pin on the neighbourhood the player is in.
/// Clicking the neighbourhood you are in goes back to it; clicking a locked one explains how to open it.
/// For now "unlocked" and "current" are tick boxes in the Inspector;
/// the neighbourhoods system will set them from the save with SetUnlocked and SetCurrent.
/// </summary>
public class MapMarker : MonoBehaviour
{
    #region Serialized Fields

    [Header("Neighbourhood")]
    // The name shown on the map, for example "Suburbs" or "Downtown".
    [SerializeField] private string _displayName = "Suburbs";

    // Whether the player has opened this neighbourhood.
    [SerializeField] private bool _isUnlocked;

    // Whether this is the neighbourhood the player is in right now.
    [SerializeField] private bool _isCurrent;

    // What the player must do to open it. [TextArea] gives a bigger box in the Inspector.
    [TextArea]
    [SerializeField] private string _lockedHint = "Rescue 10M cats in one run, then take Adoption Day.";

    [Header("Parts of the marker")]
    // The clickable part of the marker.
    [SerializeField] private Button _button;

    // The neighbourhood's name under the marker.
    [SerializeField] private TMP_Text _nameText;

    // The padlock, shown while locked.
    [SerializeField] private GameObject _lockIcon;

    // The fog over the neighbourhood's area, shown while locked.
    [SerializeField] private GameObject _fog;

    // The coloured area of the neighbourhood, shown once it is unlocked.
    [SerializeField] private GameObject _unlockedArea;

    // The "You are here" pin.
    [SerializeField] private GameObject _youAreHere;

    [Header("Shared with the other markers")]
    // The switcher, so clicking your own neighbourhood can close the map.
    [SerializeField] private ScreenSwitcher _screens;

    // One line of text on the map panel for messages like "Downtown is locked".
    [SerializeField] private TMP_Text _infoText;

    #endregion

    #region Properties

    /// <summary>
    /// Whether the player has opened this neighbourhood.
    /// </summary>
    public bool IsUnlocked => _isUnlocked;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Runs every time the map opens, because the panel was just switched on.
    /// Starts listening to the click and redraws the marker.
    /// </summary>
    private void OnEnable()
    {
        _button.onClick.AddListener(OnClicked);

        // Clear the old message. Every marker does this when the map opens; doing it twice is harmless.
        ShowInfo("");

        Refresh();
    }

    /// <summary>
    /// Runs every time the map closes. Stops listening.
    /// </summary>
    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClicked);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Opens or locks this neighbourhood. The neighbourhoods lesson calls this after Adoption Day and after loading.
    /// </summary>
    /// <param name="unlocked">True if the player has opened it.</param>
    public void SetUnlocked(bool unlocked)
    {
        _isUnlocked = unlocked;
        Refresh();
    }

    /// <summary>
    /// Marks this as the neighbourhood the player is in, or not.
    /// </summary>
    /// <param name="current">True if the player is here.</param>
    public void SetCurrent(bool current)
    {
        _isCurrent = current;
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Makes the marker match its state: name, lock, fog and pin.
    /// </summary>
    private void Refresh()
    {
        _nameText.text = _displayName;

        // "!" means "not": the lock and the fog show only while the neighbourhood is NOT open.
        SetVisible(_lockIcon, !_isUnlocked);
        SetVisible(_fog, !_isUnlocked);
        // No "!" here: the coloured area shows only while the neighbourhood IS open.
        SetVisible(_unlockedArea, _isUnlocked);
        SetVisible(_youAreHere, _isCurrent);
    }

    /// <summary>
    /// Called when the player clicks the marker.
    /// </summary>
    private void OnClicked()
    {
        // Locked: explain how to open it, and stay on the map.
        if (!_isUnlocked)
        {
            ShowInfo($"{_displayName} is locked. {_lockedHint}");
            return;
        }

        // The player's own neighbourhood: close the map and go back to it.
        if (_isCurrent)
        {
            _screens.Close();
            return;
        }

        // Open but not the current one: travelling between neighbourhoods comes in the neighbourhoods lesson.
        ShowInfo($"Travelling to {_displayName} comes in a later lesson.");
    }

    /// <summary>
    /// Writes a message on the map panel.
    /// </summary>
    /// <param name="message">The text to show. An empty string clears it.</param>
    private void ShowInfo(string message)
    {
        // Guard: no info text on this map.
        if (_infoText == null)
        {
            return;
        }

        _infoText.text = message;
    }

    /// <summary>
    /// Shows or hides one part of the marker.
    /// </summary>
    /// <param name="part">The GameObject to show or hide.</param>
    /// <param name="visible">True to show it.</param>
    private void SetVisible(GameObject part, bool visible)
    {
        // Guard: this marker does not have that part (for example no fog drawn yet).
        if (part == null)
        {
            return;
        }

        part.SetActive(visible);
    }

    #endregion
}