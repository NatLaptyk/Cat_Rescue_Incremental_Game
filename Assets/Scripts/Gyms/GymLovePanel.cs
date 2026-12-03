using UnityEngine;

/// <summary>
/// Gym tool for scn_gym_Shop: a small window of buttons that add Love, so the shop can be tested without clicking.
/// Drawn with IMGUI (OnGUI) so it does not depend on the game's UI system.
/// GameState.AddCats is the only public way to add Love, and it applies the global multiplier, so each button divides
/// by that multiplier first: +1K always adds exactly 1,000 Love. Cats and Lifetime Cats go up by the same amount.
/// Gym code is test tooling only. It is never part of the game, and gym scenes are never added to Build Settings.
/// </summary>
public class GymLovePanel : MonoBehaviour
{
    #region Serialized Fields

    [Tooltip("The scene's GameState, which holds the Love. Leave empty to find it when Play starts.")]
    [SerializeField] private GameState _gameState;

    [Tooltip("The amount of Love each button adds, one button per entry.")]
    [SerializeField] private double[] _amounts = { 100, 1_000, 10_000, 100_000, 1_000_000 };

    [Tooltip("Where the window sits on screen, in pixels at 720p. Taller screens scale it up. Drag the title to move it.")]
    [SerializeField] private Rect _windowRect = new Rect(1060f, 10f, 210f, 10f);

    #endregion

    #region Private Fields

    // The screen height the window size is designed for. Taller screens scale the window up so the text stays readable.
    private const float ReferenceHeight = 720f;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Finds the GameState if none was assigned.
    /// </summary>
    private void Awake()
    {
        if (_gameState == null)
        {
            _gameState = FindFirstObjectByType<GameState>();
        }
    }

    /// <summary>
    /// Unity calls OnGUI to draw IMGUI. GUI.matrix scales the window and converts the mouse position to match.
    /// </summary>
    private void OnGUI()
    {
        float scale = Mathf.Max(1f, Screen.height / ReferenceHeight);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        _windowRect = GUILayout.Window(GetInstanceID(), _windowRect, DrawWindow, "Gym: add Love");
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Draws the current Love and one button per amount.
    /// </summary>
    /// <param name="id">The window id IMGUI passes in; unused.</param>
    private void DrawWindow(int id)
    {
        if (_gameState == null)
        {
            GUILayout.Label("No GameState in this scene.");
            GUI.DragWindow();
            return;
        }

        GUILayout.Label($"Love: {NumberFormatter.Format(_gameState.Love)}");

        foreach (double amount in _amounts)
        {
            if (GUILayout.Button($"+{NumberFormatter.Format(amount)} Love"))
            {
                AddLove(amount);
            }
        }

        GUI.DragWindow();
    }

    /// <summary>
    /// Adds exactly this much Love, whatever the global multiplier is.
    /// </summary>
    /// <param name="amount">The Love to add.</param>
    private void AddLove(double amount)
    {
        // Guard: a multiplier of 0 would divide by zero. The game never sets one, but the field is editable.
        double multiplier = _gameState.GlobalMultiplier > 0 ? _gameState.GlobalMultiplier : 1;
        _gameState.AddCats(amount / multiplier);
    }

    #endregion
}
