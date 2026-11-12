using System.Globalization;
using UnityEngine;

/// <summary>
/// Shows what a laser click earned: listens to the laser and pops a floating "+X Love" text at the dot.
/// The laser knows nothing about texts; this script is the only link between the two.
/// </summary>
public class ClickFeedback : MonoBehaviour
{
    #region Serialized Fields

    // The laser whose clicks we show.
    [SerializeField] private LaserPointer _laser;

    // The FloatingText prefab to copy for every click.
    [SerializeField] private FloatingText _floatingTextPrefab;

    // How far above the dot the text starts, so the cursor does not cover it.
    [SerializeField] private float _heightAboveDot = 0.6f;

    // The text starts up to this far left or right of the dot, so fast clicks do not stack exactly.
    [SerializeField] private float _sideSpread = 0.3f;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the laser.
    /// </summary>
    private void OnEnable()
    {
        _laser.Clicked += OnClicked;
    }

    /// <summary>
    /// Stops listening, so a disabled ClickFeedback is never called.
    /// </summary>
    private void OnDisable()
    {
        _laser.Clicked -= OnClicked;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the laser's Clicked event. The two parameters are the two values the event sends.
    /// </summary>
    /// <param name="position">Where the dot was when the player clicked.</param>
    /// <param name="loveGained">How much Love the click paid out.</param>
    private void OnClicked(Vector3 position, double loveGained)
    {
        // Guard: no text prefab assigned.
        if (_floatingTextPrefab == null)
        {
            return;
        }

        // Start a little above the dot, and a random bit to the left or right.
        Vector3 start = position;
        start.y += _heightAboveDot;
        start.x += Random.Range(-_sideSpread, _sideSpread);

        FloatingText text = Instantiate(_floatingTextPrefab, start, Quaternion.identity);
        text.Show($"+{FormatLove(loveGained)} Love");
    }

    /// <summary>
    /// Turns the amount into short text: "3", "3.5", "1.2K".
    /// </summary>
    /// <param name="love">The Love gained.</param>
    /// <returns>The amount as text.</returns>
    private string FormatLove(double love)
    {
        // Under 1,000: at most one decimal, and only when it is not zero ("3", not "3.0").
        // A two-cat pounce pays x3.5, so halves do happen.
        if (love < 1000)
        {
            return love.ToString("0.#", CultureInfo.InvariantCulture);
        }

        // 1,000 and up: the same short form as the HUD.
        return NumberFormatter.Format(love);
    }

    #endregion
}
