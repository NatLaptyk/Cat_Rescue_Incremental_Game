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
    /// Pounce: fly to the clicked point, hold the pose briefly, then leave.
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

        StartLeaving();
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
        _target = _playArea.RandomPointInside();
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
    /// Whether the dot is on and within a radius of this cat.
    /// </summary>
    /// <param name="radius">Distance in world units.</param>
    /// <returns>True if the cat should care about the dot.</returns>
    private bool DotIsNear(float radius)
    {
        if (!_laser.IsOn)
        {
            return false;
        }

        return Vector3.Distance(transform.position, _laser.Position) <= radius;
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

    #endregion
}
