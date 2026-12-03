using UnityEngine;

/// <summary>
/// Gym tool for scn_gym_CatCards: a window with a Give cat card button. It awards a card the same way catching a
/// golden cat does (CardCollection.TryAwardNewCard, which shows the card pop-up) and plays the heart rain with it.
/// When every card is owned, the button gives nothing and the window says so.
/// Drawn with IMGUI (OnGUI) so it does not depend on the game's UI system.
/// Gym code is test tooling only. It is never part of the game, and gym scenes are never added to Build Settings.
/// </summary>
public class GymCardPanel : MonoBehaviour
{
    #region Serialized Fields

    [Tooltip("The scene's CardCollection, which holds the cards and picks a new one.")]
    [SerializeField] private CardCollection _collection;

    [Tooltip("The heart rain to play when a card is given. Leave empty to give cards without it.")]
    [SerializeField] private HeartRain _heartRain;

    [Tooltip("Where the window sits on screen, in pixels at 720p. Taller screens scale it up. Drag the title to move it.")]
    [SerializeField] private Rect _windowRect = new Rect(10f, 10f, 210f, 10f);

    #endregion

    #region Private Fields

    // The screen height the window size is designed for. Taller screens scale the window up so the text stays readable.
    private const float ReferenceHeight = 720f;

    // What the last button press did, shown under the button.
    private string _lastResult = "";

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls OnGUI to draw IMGUI. GUI.matrix scales the window and converts the mouse position to match.
    /// </summary>
    private void OnGUI()
    {
        float scale = Mathf.Max(1f, Screen.height / ReferenceHeight);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        _windowRect = GUILayout.Window(GetInstanceID(), _windowRect, DrawWindow, "Gym: cat cards");
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Draws the owned count, the button and the last result.
    /// </summary>
    /// <param name="id">The window id IMGUI passes in; unused.</param>
    private void DrawWindow(int id)
    {
        if (_collection == null)
        {
            GUILayout.Label("No CardCollection assigned.");
            GUI.DragWindow();
            return;
        }

        GUILayout.Label($"Cards owned: {_collection.OwnedCount} / {_collection.TotalCount}");

        if (GUILayout.Button("Give cat card"))
        {
            GiveCard();
        }

        if (_lastResult.Length > 0)
        {
            GUILayout.Label(_lastResult);
        }

        GUI.DragWindow();
    }

    /// <summary>
    /// Awards a card the player does not own yet and plays the heart rain. Nothing happens when every card is owned.
    /// </summary>
    private void GiveCard()
    {
        // Guard: every card is owned, so there is nothing to give and no rain to play.
        if (!_collection.TryAwardNewCard())
        {
            _lastResult = "Every card is owned.";
            return;
        }

        _lastResult = "Card given.";

        if (_heartRain != null)
        {
            _heartRain.Play();
        }
    }

    #endregion
}
