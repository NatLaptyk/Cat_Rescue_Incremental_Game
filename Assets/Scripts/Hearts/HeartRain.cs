using UnityEngine;

/// <summary>
/// A rain of hearts over the whole screen. Play starts it; hearts then drop in along the top edge of the
/// camera's view for a short time. 
/// The hearts are borrowed from the same HeartPool the bursts use and launched downward.
/// </summary>
public class HeartRain : MonoBehaviour
{
    #region Serialized Fields

    // The pool the hearts are borrowed from. Drag the HeartPool object from the Hierarchy here.
    [SerializeField] private HeartPool _heartPool;

    // The heart pictures. One is picked at random for each heart.
    [SerializeField] private Sprite[] _heartSprites;

    // How many hearts one rain drops.
    [SerializeField] private int _heartCount = 80;

    // Over how many seconds the hearts appear.
    [SerializeField] private float _duration = 1.5f;

    // How fast a heart starts falling, in world units per second. X is the slowest, Y the fastest.
    [SerializeField] private Vector2 _fallSpeed = new Vector2(0.5f, 3f);

    // A heart drifts up to this fast to the left or right, in world units per second.
    [SerializeField] private float _sideSpeed = 1f;

    // How long a heart lives, in seconds. X is the shortest life, Y the longest.
    [SerializeField] private Vector2 _lifetime = new Vector2(1.2f, 2.2f);

    #endregion

    #region Private Fields

    // The camera whose view the hearts fall through. Cached in Awake.
    private Camera _camera;

    // How many hearts of the current rain are still to come.
    private int _heartsLeft;

    // Seconds between two hearts.
    private float _interval;

    // Seconds until the next heart.
    private float _timer;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Camera.main searches the scene, so it is done once here.
    /// </summary>
    private void Awake()
    {
        _camera = Camera.main;
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickRain();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Starts a rain of hearts. GoldenCatCatcher calls this when the golden cat is caught.
    /// </summary>
    public void Play()
    {
        // Guard: no pool to borrow from or no pictures to show.
        if (_heartPool == null || _heartSprites.Length == 0)
        {
            return;
        }

        _heartsLeft = _heartCount;

        // Example: 1.5 seconds for 80 hearts is one heart every 0.019 seconds.
        // Mathf.Max keeps the count at 1 or more, so there is never a division by zero.
        _interval = _duration / Mathf.Max(_heartCount, 1);

        _timer = 0f;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Drops the hearts that are due this frame.
    /// </summary>
    private void TickRain()
    {
        // Guard: no rain is going on.
        if (_heartsLeft <= 0)
        {
            return;
        }

        _timer -= Time.deltaTime;

        // "while" repeats its body as long as the condition is true. One frame lasts about 0.017 seconds,
        // so on most frames one heart is due, and on a slow frame several are.
        while (_timer <= 0f && _heartsLeft > 0)
        {
            SpawnOneHeart();
            _heartsLeft--;
            _timer += _interval;
        }
    }

    /// <summary> 
    /// Borrows one heart from the pool, puts it just above the top of the screen and sends it falling.
    /// </summary>
    private void SpawnOneHeart()
    {
        // orthographicSize is half the height of what the camera sees, in world units.
        float halfHeight = _camera.orthographicSize;

        // aspect is the screen's width divided by its height, so this is half the width of what the camera sees.
        float halfWidth = halfHeight * _camera.aspect;

        Vector3 centre = _camera.transform.position;

        // Anywhere along the width of the screen, a little above its top edge.
        float x = Random.Range(centre.x - halfWidth, centre.x + halfWidth);
        float y = centre.y + halfHeight + 0.3f;

        // z = 0 is where the cats live. The camera itself sits at z = -10.
        Vector3 position = new Vector3(x, y, 0f);

        Heart heart = _heartPool.Get(position);

        // Random.Range with whole numbers excludes the max, so this is always a valid index.
        Sprite sprite = _heartSprites[Random.Range(0, _heartSprites.Length)];

        // A little to the left or right, and downward. Down is a negative y.
        float sideways = Random.Range(-_sideSpeed, _sideSpeed);
        float down = Random.Range(_fallSpeed.x, _fallSpeed.y);
        Vector3 velocity = new Vector3(sideways, -down, 0f);

        float lifetime = Random.Range(_lifetime.x, _lifetime.y);

        heart.Launch(sprite, velocity, lifetime);
    }

    #endregion
}
