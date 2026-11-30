using UnityEngine;

/// <summary>
/// The rare golden cat. It takes no notice of the laser: it races from spot to spot, stops for a moment,
/// races on, and leaves the map by itself after a while. The player catches it by clicking right on it.
/// It is built from the same parts as an ordinary cat: a CatBody child draws it and a CatCoat holds its pictures.
/// The spawner creates it from a prefab and calls Initialize.
/// </summary>
public class GoldenCat : MonoBehaviour
{
    #region Serialized Fields

    [Header("Parts")]
    // The child object that draws and animates the cat. Dragged in on the prefab.
    [SerializeField] private CatBody _body;

    // Layers the cat may not run across (the buildings).
    [SerializeField] private LayerMask _blockedLayers;

    [Header("Behaviour")]
    // How fast it runs, in world units per second. An ordinary cat runs at 2.6.
    [SerializeField] private float _runSpeed = 4.5f;

    // How long it stops between two runs. X is the shortest time, Y the longest, in seconds.
    [SerializeField] private Vector2 _pauseSeconds = new Vector2(0.4f, 1.2f);

    // How long it stays on the map before it heads for the edge, in seconds.
    [SerializeField] private float _staySeconds = 20f;

    [Header("Animation")]
    // Pictures per second while running.
    [SerializeField] private float _runFramesPerSecond = 12f;

    // Pictures per second while standing still.
    [SerializeField] private float _standFramesPerSecond = 4f;

    #endregion

    #region Private Fields

    // How far above the ground the middle of a cat is, in world units.
    private const float BodyHeight = 0.15f;

    // Given by Initialize: which pictures to draw.
    private CatCoat _coat;

    // Given by Initialize: the rectangle to run around in.
    private PlayArea _playArea;

    // Given by Initialize: the object in the scene that throws the hearts when this cat is caught.
    private HeartBurst _heartBurst;

    // Where the cat is running to.
    private Vector3 _target;

    // Seconds left to stand still. Zero or less means the cat is running.
    private float _pauseTimer;

    // Seconds left before the cat leaves.
    private float _stayTimer;

    // True once the cat is on its way out to the edge.
    private bool _isExiting;

    #endregion

    #region Properties

    // The middle of the cat's picture. The cat's position is the ground under it, so the middle is a little higher.
    public Vector3 Centre => transform.position + new Vector3(0f, BodyHeight, 0f);

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame. It only delegates; the logic lives in Tick.
    /// </summary>
    private void Update()
    {
        Tick();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Gives the cat what it needs and sends it on its first run. Called once by GoldenCatSpawner right after Instantiate.
    /// </summary>
    /// <param name="coat">The gold coat: which pictures to draw.</param>
    /// <param name="playArea">The rectangle to run around in.</param>
    /// <param name="heartBurst">Throws the hearts when this cat is caught.</param>

    public void Initialize(CatCoat coat, PlayArea playArea, HeartBurst heartBurst)
    {
        _coat = coat;
        _playArea = playArea;
        _stayTimer = _staySeconds;
        _heartBurst = heartBurst;

        PickNextRun();
    }

    /// <summary>
    /// The player clicked the cat: leave a burst of hearts and remove the cat. GoldenCatCatcher calls this.
    /// </summary>
    public void Catch()
    {
        // The burst is optional. Without it the cat simply disappears.
        if (_heartBurst != null)
        {
            _heartBurst.Play(Centre);
        }

        // Destroy removes the cat at the end of the frame.
        Destroy(gameObject);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// One frame of the cat's life: stand still, or run, and decide what comes next on arrival.
    /// </summary>
    private void Tick()
    {
        // Guard: Initialize has not run yet (for example the prefab dropped into the scene by hand).
        if (_playArea == null)
        {
            return;
        }

        _stayTimer -= Time.deltaTime;

        // Standing still: count the pause down, then choose where to run next.
        if (_pauseTimer > 0f)
        {
            _pauseTimer -= Time.deltaTime;

            if (_pauseTimer <= 0f)
            {
                PickNextRun();
            }

            return;
        }

        MoveTowards(_target, _runSpeed);

        // Guard: still on the way.
        if (!HasReached(_target))
        {
            return;
        }

        // Arrived at the edge of the map: the cat is gone.
        if (_isExiting)
        {
            Destroy(gameObject);
            return;
        }

        // Time is up: skip the pause and look for the way out straight away.
        if (_stayTimer <= 0f)
        {
            PickNextRun();
            return;
        }

        StartPause();
    }

    /// <summary>
    /// Chooses where to run next: the way out when time is up, otherwise a random spot on the map.
    /// </summary>
    private void PickNextRun()
    {
        // Time is up: head for the nearest edge, but only if no building is in the way.
        if (_stayTimer <= 0f)
        {
            Vector3 exit = _playArea.NearestExit(transform.position);

            if (CanReach(exit))
            {
                _target = exit;
                _isExiting = true;
                _body.Play(_coat.Walk, _runFramesPerSecond, false);
                return;
            }

            // A building is in the way. Run somewhere else first and try again from there.
        }

        _target = RandomFreePoint();

        // Guard: no clear path turned up, so the target is where the cat already is. Stand a moment and try again.
        if (HasReached(_target))
        {
            StartPause();
            return;
        }

        _body.Play(_coat.Walk, _runFramesPerSecond, false);
    }

    /// <summary>
    /// Stops the cat for a short random time.
    /// </summary>
    private void StartPause()
    {
        float length = Random.Range(_pauseSeconds.x, _pauseSeconds.y);

        // Mathf.Max picks the bigger number: a pause is never shorter than a tenth of a second.
        _pauseTimer = Mathf.Max(length, 0.1f);

        _body.Play(_coat.Stand, _standFramesPerSecond, false);
    }

    /// <summary>
    /// Whether the cat can get to a point in a straight line without crossing the ground a building stands on.
    /// This is the same rule as Cat.CanReach.
    /// </summary>
    /// <param name="point">Where the cat would go.</param>
    /// <returns>True if the way is clear.</returns>
    private bool CanReach(Vector3 point)
    {
        // Vector2 is a point with only x and y, which is what 2D physics works with.
        Vector2 feetNow = transform.position;
        Vector2 feetThere = point;

        // Special case: the cat is already standing on a footprint, so every line from here would count as blocked.
        // Only ask that the destination is free.
        if (Physics2D.OverlapPoint(feetNow, _blockedLayers) != null)
        {
            return Physics2D.OverlapPoint(feetThere, _blockedLayers) == null;
        }

        // Linecast draws an invisible line between two points and reports the first collider it touches on those layers.
        RaycastHit2D hit = Physics2D.Linecast(feetNow, feetThere, _blockedLayers);

        // No collider means nothing is in the way.
        return hit.collider == null;
    }

    /// <summary>
    /// Picks a random point on the map that the cat can run straight to.
    /// </summary>
    /// <returns>A point to run to, or the cat's own position when no such point turned up.</returns>
    private Vector3 RandomFreePoint()
    {
        // Try up to 20 random points and take the first one with a clear path.
        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector3 point = _playArea.RandomPointInside();

            if (CanReach(point))
            {
                return point;
            }
        }

        // Twenty misses in a row: stay put. PickNextRun sees that and lets the cat stand a moment.
        return transform.position;
    }

    /// <summary>
    /// Moves one frame's worth toward a point and faces the direction of travel.
    /// </summary>
    /// <param name="target">Where to go.</param>
    /// <param name="speed">World units per second.</param>
    private void MoveTowards(Vector3 target, float speed)
    {
        float sideways = target.x - transform.position.x;

        // Only turn when the target is clearly to one side.
        if (Mathf.Abs(sideways) > 0.01f)
        {
            _body.FaceLeft(sideways < 0f);
        }

        // MoveTowards steps at most speed x deltaTime toward the target and never overshoots it.
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    /// <summary>
    /// Whether the cat is practically at a point.
    /// </summary>
    /// <param name="target">The point to test.</param>
    /// <returns>True within 5 cm.</returns>
    private bool HasReached(Vector3 target)
    {
        return Vector3.Distance(transform.position, target) < 0.05f;
    }

    #endregion
}

