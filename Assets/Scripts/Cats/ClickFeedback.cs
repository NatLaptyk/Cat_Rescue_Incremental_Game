using System.Globalization;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Shows what a laser click earned: listens to the laser and pops a floating "+X Love" text at the dot.
/// The laser knows nothing about texts; this script is the only link between the two.
/// The texts come from a pool: a text whose time is up is switched off and used again for a later click.
/// </summary>
public class ClickFeedback : MonoBehaviour
{
    #region Serialized Fields

    // The laser whose clicks we show.
    [SerializeField] private LaserPointer _laser;

    // The FloatingText prefab to copy when the pool has no free text left.
    [SerializeField] private FloatingText _floatingTextPrefab;

    // How far above the dot the text starts, so the cursor does not cover it.
    [SerializeField] private float _heightAboveDot = 0.6f;

    // The text starts up to this far left or right of the dot, so fast clicks do not stack exactly.
    [SerializeField] private float _sideSpread = 0.3f;

    #endregion

    #region Private Fields

    // The most free texts the pool keeps for later. A text lives about a second, so even very fast clicking stays far below this.
    private const int MaxFreeTexts = 100;

    // Unity's ready-made pool. ObjectPool<FloatingText> reads "a pool of FloatingTexts".
    private ObjectPool<FloatingText> _pool;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads, before OnEnable and before the first frame. It only delegates.
    /// </summary>
    private void Awake()
    {
        CreatePool();
    }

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

        // Get hands out a free text from the pool, or makes a new one when none is free.
        FloatingText text = _pool.Get();
        text.transform.position = start;

        // Show sets the words and gives the text a fresh start, whether it is brand new or has been on screen before.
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

    /// <summary>
    /// Creates the pool and tells it which of our methods does which job.
    /// </summary>
    private void CreatePool()
    {
        // The same four jobs as in HeartPool and CatSpawner: make one, switch it on, switch it off, get rid of one.
        // The method names have no brackets after them: we hand over the method itself, we do not call it here.
        _pool = new ObjectPool<FloatingText>(
            createFunc: CreateText,
            actionOnGet: OnTakenFromPool,
            actionOnRelease: OnReturnedToPool,
            actionOnDestroy: DestroyText,
            // In the Editor, report an error if the same text is put back twice.
            collectionCheck: true,
            // How much room the pool's list starts with. It grows by itself; no text is created here.
            defaultCapacity: 10,
            maxSize: MaxFreeTexts);
    }

    /// <summary>
    /// Called by the pool when a text is asked for and none is free. Makes one more text.
    /// </summary>
    /// <returns>The new text.</returns>
    private FloatingText CreateText()
    {
        // Instantiate(prefab, parent): the text becomes a child of this object, which keeps the Hierarchy tidy.
        FloatingText text = Instantiate(_floatingTextPrefab, transform);

        // Listen to this text once, here, where it is made. It will be shown again and again,
        // and one "+=" is enough for all of its lives.
        text.Finished += OnTextFinished;

        return text;
    }

    /// <summary>
    /// Called by the pool every time a text goes out, new or used. Switches the text on.
    /// </summary>
    /// <param name="text">The text that is going out.</param>
    private void OnTakenFromPool(FloatingText text)
    {
        text.gameObject.SetActive(true);
    }

    /// <summary>
    /// Called by the pool every time a text comes back. Switches the text off:
    /// it is no longer drawn and its Update no longer runs, but it still exists.
    /// </summary>
    /// <param name="text">The text that came back.</param>
    private void OnReturnedToPool(FloatingText text)
    {
        text.gameObject.SetActive(false);
    }

    /// <summary>
    /// Called by the pool when a text comes back and the pool already holds MaxFreeTexts free texts.
    /// That takes more than a hundred texts on screen at once, but a pool with a size limit needs the method all the same.
    /// </summary>
    /// <param name="text">The text the pool has no room for.</param>
    private void DestroyText(FloatingText text)
    {
        Destroy(text.gameObject);
    }

    /// <summary>
    /// Called by a text's Finished event. Puts the text back in the pool.
    /// </summary>
    /// <param name="text">The text whose time is up.</param>
    private void OnTextFinished(FloatingText text)
    {
        _pool.Release(text);
    }

    #endregion
}
