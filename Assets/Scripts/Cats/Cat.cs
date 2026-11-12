using UnityEngine;

/// <summary>
/// One stray cat on screen. Wanders, stalks the laser dot when it comes close, leaps on it when the
/// player clicks nearby, then trots off the edge and is destroyed. The spawner creates cats from a prefab
/// and calls Initialize, so this script never looks anything up by itself.
/// </summary>
public class Cat : MonoBehaviour
{
    #region Serialized Fields

    // Draws the current pose. Dragged in on the prefab.
    [SerializeField] private SpriteRenderer _spriteRenderer;

    // World units per second while wandering.
    [SerializeField] private float _wanderSpeed = 1.2f;

    // World units per second while creeping toward the dot.
    [SerializeField] private float _stalkSpeed = 2.5f;

    // World units per second during the leap.
    [SerializeField] private float _pounceSpeed = 6f;

    // World units per second while leaving.
    [SerializeField] private float _leaveSpeed = 4f;

    // How close the dot must be for the cat to notice it (about 250 px).
    [SerializeField] private float _noticeRadius = 2.5f;

    // The cat stops this far from the dot so several cats can crowd around it.
    [SerializeField] private float _stopDistance = 0.45f;

    // Shortest sit between wander targets, in seconds.
    [SerializeField] private float _pauseMin = 0.5f;

    // Longest sit between wander targets, in seconds.
    [SerializeField] private float _pauseMax = 2f;

    // How long the pounce pose is held on the dot before the cat leaves, in seconds.
    [SerializeField] private float _pounceHold = 0.3f;

    // The heart burst this cat turns into after a pounce. Drag the HeartBurst prefab here on the cat prefab.
    [SerializeField] private HeartBurst _heartBurstPrefab;

    // Layers a cat may not pick as a place to walk to (the buildings). Set on the cat prefab.
    [SerializeField] private LayerMask _blockedLayers;

    #endregion

    #region Private Fields

    // Given by Initialize: the dot to watch.
    private LaserPointer _laser;

    // Given by Initialize: which colour and poses to draw.
    private CatCoat _coat;

    // Given by Initialize: the rectangle to live in.
    private PlayArea _playArea;

    // What the cat is doing right now.
    private CatState _state = CatState.Wander;

    // Where the cat is heading in its current state.
    private Vector3 _target;

    // Seconds left to sit still (Wander) or to hold the pounce pose (Pounce).
    private float _timer;

    #endregion

    #region Properties

    // A cat can only leap while wandering or stalking, never twice.
    public bool CanPounce => _state == CatState.Wander || _state == CatState.Stalk;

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
    /// Gives the cat what it needs to live. Called once by CatSpawner right after Instantiate.
    /// </summary>
    /// <param name="laser">The laser pointer to watch.</param>
    /// <param name="coat">Which colour and poses to draw.</param>
    /// <param name="playArea">The rectangle to wander in.</param>
    public void Initialize(LaserPointer laser, CatCoat coat, PlayArea playArea)
    {
        _laser = laser;
        _coat = coat;
        _playArea = playArea;

        StartWandering();
    }

    /// <summary>
    /// Makes the cat leap onto a point. LaserPointer calls this for every cat within pounce range of a click.
    /// </summary>
    /// <param name="point">Where the dot was when the player clicked.</param>
    public void PounceAt(Vector3 point)
    {
        _state = CatState.Pounce;
        _target = point;
        _timer = _pounceHold;
        _spriteRenderer.sprite = _coat.Pounce;
    }

    /// <summary>
    /// Whether the cat can get to a point in a straight line without its feet crossing the ground a building stands on.
    /// The cat uses it to choose where to walk; LaserPointer uses it to choose which cats may leap.
    /// </summary>
    /// <param name="point">Where the cat would go, measured like transform.position (the middle of the cat).</param>
    /// <returns>True if the way is clear.</returns>
    public bool CanReach(Vector3 point)
    {
        // Footprints are about where feet may stand, so both ends of the line are moved down to the feet.
        // Vector2 is a point with only x and y, which is what 2D physics works with.
        Vector3 feetOffset = FeetOffset();
        Vector2 feetNow = transform.position + feetOffset;
        Vector2 feetThere = point + feetOffset;

        // Special case: the cat is already standing on a footprint, so every line from here would count as blocked.
        // Only ask that the destination is free. The cat then walks straight out instead of sitting there for ever.
        if (Physics2D.OverlapPoint(feetNow, _blockedLayers) != null)
        {
            return Physics2D.OverlapPoint(feetThere, _blockedLayers) == null;
        }

        // Linecast draws an invisible line between two points and reports the first collider it touches on those layers.
        RaycastHit2D hit = Physics2D.Linecast(feetNow, feetThere, _blockedLayers);

        // No collider means nothing is in the way. A destination that is itself on a footprint also fails here.
        return hit.collider == null;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Runs the behaviour for the current state. A switch on the enum keeps the four behaviours in four methods.
    /// </summary>
    private void Tick()
    {
        // Guard: Initialize has not run yet (for example the prefab template dropped into the scene).
        if (_laser == null)
        {
            return;
        }

        switch (_state)
        {
            case CatState.Wander:
                TickWander();
                break;

            case CatState.Stalk:
                TickStalk();
                break;

            case CatState.Pounce:
                TickPounce();
                break;

            case CatState.Leave:
                TickLeave();
                break;
        }
    }

    /// <summary>
    /// Wander: walk to a random point, sit for a moment, pick another. Switches to Stalk when the dot comes close.
    /// </summary>
    private void TickWander()
    {
        if (DotIsNear(_noticeRadius))
        {
            _state = CatState.Stalk;
            return;
        }

        // Sitting: count the pause down, then choose a new target.
        if (_timer > 0f)
        {
            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                PickWanderTarget();
            }

            return;
        }

        MoveTowards(_target, _wanderSpeed);

        if (HasReached(_target))
        {
            _timer = Random.Range(_pauseMin, _pauseMax);
            _spriteRenderer.sprite = _coat.Idle;
        }
    }

    /// <summary>
    /// Stalk: creep toward the dot and wait next to it. Goes back to Wander when the dot moves away or switches off.
    /// </summary>
    private void TickStalk()
    {
        // 1.2x the notice radius on the way out, so a cat at the edge does not flip between states every frame.
        if (!DotIsNear(_noticeRadius * 1.2f))
        {
            StartWandering();
            return;
        }

        _spriteRenderer.sprite = _coat.Stalk;

        // Close enough: crouch and wait for the click.
        if (Vector3.Distance(transform.position, _laser.Position) <= _stopDistance)
        {
            return;
        }

        MoveTowards(_laser.Position, _stalkSpeed);
    }

    /// <summary>
    /// Pounce: fly to the clicked point, hold the pose briefly, then burst into hearts.
    /// </summary>
    private void TickPounce()
    {
        if (!HasReached(_target))
        {
            MoveTowards(_target, _pounceSpeed);
            return;
        }

        _timer -= Time.deltaTime;

        if (_timer > 0f)
        {
            return;
        }

        BurstIntoHearts();
    }

    /// <summary>
    /// The rescue moment: leaves a burst of hearts where the cat is and removes the cat.
    /// </summary>
    private void BurstIntoHearts()
    {
        // Guard: no burst prefab assigned. Do what the cat did before: trot off the edge.
        if (_heartBurstPrefab == null)
        {
            StartLeaving();
            return;
        }
        // Create the burst at the cat's position. Quaternion.identity means "no rotation".
        // No parent is given, so the burst is not a child of the cat and survives the cat being destroyed.
        Instantiate(_heartBurstPrefab, transform.position, Quaternion.identity);

        // Destroy removes the cat at the end of the frame; the spawner's child count drops by one.
        Destroy(gameObject);
    }

    /// <summary>
    /// Leave: trot to the nearest edge; once there, the cat is gone for good.
    /// </summary>
    private void TickLeave()
    {
        MoveTowards(_target, _leaveSpeed);

        if (!HasReached(_target))
        {
            return;
        }

        // Destroy removes the GameObject at the end of the frame; the spawner's child count drops by one.
        Destroy(gameObject);
    }

    /// <summary>
    /// Switches to Wander with a fresh target.
    /// </summary>
    private void StartWandering()
    {
        _state = CatState.Wander;
        _timer = 0f;
        PickWanderTarget();
    }

    /// <summary>
    /// Chooses a new random point to walk to and shows the walking pose.
    /// </summary>
    private void PickWanderTarget()
    {
        _target = RandomFreePoint();
        _spriteRenderer.sprite = _coat.Walk;
    }

    /// <summary>
    /// Switches to Leave, heading for the nearest edge.
    /// </summary>
    private void StartLeaving()
    {
        _state = CatState.Leave;
        _target = _playArea.NearestExit(transform.position);
        _spriteRenderer.sprite = _coat.Walk;
    }

    /// <summary>
    /// Whether the dot is on, within a radius of this cat, and somewhere the cat can get to.
    /// </summary>
    /// <param name="radius">Distance in world units.</param>
    /// <returns>True if the cat should care about the dot.</returns>
    private bool DotIsNear(float radius)
    {
        if (!_laser.IsOn)
        {
            return false;
        }

        // Guard: too far away to notice.
        if (Vector3.Distance(transform.position, _laser.Position) > radius)
        {
            return false;
        }

        // A dot on a building, or on the far side of one, is a dot the cat cannot get to, so it does not count.
        return CanReach(_laser.Position);
    }

    /// <summary>
    /// Moves one frame's worth toward a point and faces the direction of travel.
    /// </summary>
    /// <param name="target">Where to go.</param>
    /// <param name="speed">World units per second.</param>
    private void MoveTowards(Vector3 target, float speed)
    {
        // The sprites face right; flipX mirrors them when the target is to the left.
        _spriteRenderer.flipX = target.x < transform.position.x;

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

    /// <summary>
    /// Picks a random point in the play area that the cat can walk straight to without crossing a building.
    /// </summary>
    /// <returns>A point to walk to, or the cat's own position when no such point turned up.</returns>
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

        // Twenty misses in a row: stay put. The cat's own position counts as "arrived" at once.
        // TickWander then sits the cat down for a pause, and after the pause this method runs again.
        return transform.position;
    }

    /// <summary>
    /// The step from the cat's position (the middle of its sprite) down to its feet (the sprite's bottom edge).
    /// </summary>
    /// <returns>A vector pointing straight down from the position to the feet.</returns>
    private Vector3 FeetOffset()
    {
        // bounds.min.y is the lowest point of the sprite in the world: the same "feet" YSorter sorts by.
        float feetY = _spriteRenderer.bounds.min.y;

        return new Vector3(0f, feetY - transform.position.y, 0f);
    }


    #endregion
}
