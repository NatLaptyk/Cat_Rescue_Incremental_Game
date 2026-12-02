using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One stray cat on screen. It walks between spots, rests in different ways, stalks the laser dot when it
/// comes close, leaps on it when the player clicks nearby, then bursts into hearts.
/// The cat's position is the spot on the ground under it; the CatBody child draws the picture.
/// The spawner takes cats from a pool and calls Initialize, so this script never looks anything up by itself.
/// A cat is never destroyed: when its time on screen is over it says so with the Finished event,
/// and the spawner switches it off and keeps it for the next spawn.
/// </summary>
public class Cat : MonoBehaviour
{
    #region Serialized Fields

    [Header("Parts")]
    // The child object that draws and animates the cat. Dragged in on the prefab.
    [SerializeField] private CatBody _body;

    // Layers a cat may not walk across (the buildings). Set on the cat prefab.
    [SerializeField] private LayerMask _blockedLayers;

    [Header("Speeds, in world units per second")]
    // On a short stroll.
    [SerializeField] private float _wanderSpeed = 1.2f;

    // On a long trip across the map.
    [SerializeField] private float _runSpeed = 2.6f;

    // While creeping toward the dot.
    [SerializeField] private float _stalkSpeed = 2.5f;

    // While leaving.
    [SerializeField] private float _leaveSpeed = 4f;

    [Header("Walking")]
    // A stroll ends within this distance of where the cat is, in world units.
    [SerializeField] private float _strollRadius = 3f;

    // How often a walk is a long trip to anywhere on the map instead of a stroll. 0 is never, 1 is always.
    [SerializeField] private float _longTripChance = 0.15f;

    [Header("Resting: X is the shortest time, Y the longest, in seconds")]
    // Standing and looking around.
    [SerializeField] private Vector2 _standSeconds = new Vector2(0.5f, 1.5f);

    // Sitting.
    [SerializeField] private Vector2 _sitSeconds = new Vector2(1.5f, 4f);

    // Crouched with the tail swishing.
    [SerializeField] private Vector2 _tailSwishSeconds = new Vector2(2f, 5f);

    // Lying down for a nap.
    [SerializeField] private Vector2 _napSeconds = new Vector2(4f, 9f);

    [Header("The laser")]
    // How close the dot must be for the cat to notice it (about 250 px).
    [SerializeField] private float _noticeRadius = 2.5f;

    // The cat stops this far from the dot so several cats can crowd around it.
    [SerializeField] private float _stopDistance = 0.45f;

    // How long a leap lasts from take-off to landing, in seconds, however near or far the dot is.
    [SerializeField] private float _leapSeconds = 0.3f;

    // How long the landing pose is held on the dot before the hearts, in seconds.
    [SerializeField] private float _pounceHold = 0.3f;

    [Header("Keeping apart at the dot")]
    // Stalking cats that are closer together than this step away from each other, in world units.
    [SerializeField] private float _personalSpace = 0.4f;

    // How fast a cat steps away from a cat that stands right on top of it, in world units per second.
    [SerializeField] private float _stepAsideSpeed = 2f;

    [Header("Animation")]
    // Pictures per second for the walk. A run plays twice as fast.
    [SerializeField] private float _walkFramesPerSecond = 6f;

    // Pictures per second for resting animations such as the tail swish.
    [SerializeField] private float _restFramesPerSecond = 4f;

    [Header("Personality: each cat rolls its own number between X and Y")]
    // Multiplies this cat's walking and running speed.
    [SerializeField] private Vector2 _speedRange = new Vector2(0.8f, 1.25f);

    // Multiplies how long this cat rests.
    [SerializeField] private Vector2 _restRange = new Vector2(0.6f, 1.6f);

    // Multiplies how far away this cat notices the dot.
    [SerializeField] private Vector2 _curiosityRange = new Vector2(0.7f, 1.3f);

    #endregion

    #region Private Fields

    // How far above the ground the middle of a cat is, in world units. The hearts start there.
    private const float BodyHeight = 0.15f;

    // A cat ahead blocks the way from a little further off than the personal space: 1.2 times it.
    // A cat that was just nudged back then stays blocked, and does not creep straight back in.
    private const float BlockedReach = 1.2f;

    // How directly ahead a cat must be to block the way. 1 is dead ahead, 0 is to the side; 0.7 is about 45 degrees off.
    private const float AheadLimit = 0.7f;

    // Given by Initialize: the dot to watch.
    private LaserPointer _laser;

    // Given by Initialize: which colour and pictures to draw.
    private CatCoat _coat;

    // Given by Initialize: the rectangle to live in.
    private PlayArea _playArea;

    // Given by Initialize: the object in the scene that throws the hearts when this cat is rescued.
    private HeartBurst _heartBurst;

    // Given by Initialize: every cat on the map right now, this one included. The spawner keeps the list up to date.
    // IReadOnlyList is a list this script may read but not change: adding and removing cats stays the spawner's job.
    private IReadOnlyList<Cat> _cats;

    // What the cat is doing right now.
    private CatState _state = CatState.Wander;

    // Where the cat is heading in its current state.
    private Vector3 _target;

    // Seconds left to rest (Wander) or to hold the landing pose (Pounce).
    private float _timer;

    // Where the cat was when its leap started.
    private Vector3 _leapStart;

    // Seconds since the leap started.
    private float _leapTime;

    // How fast the cat is walking to its current wander target.
    private float _moveSpeed;

    // True from the moment the cat appears until it has chosen its first walk.
    private bool _isNewArrival;

    // True while lying down. A napping cat only notices a dot that comes close.
    private bool _isNapping;

    // True while the cat sits next to the dot, waiting for the click.
    private bool _isWaitingAtDot;

    // This cat's own speed multiplier, rolled once in Initialize.
    private float _speedFactor = 1f;

    // This cat's own rest-time multiplier, rolled once in Initialize.
    private float _restFactor = 1f;

    // This cat's own notice-radius multiplier, rolled once in Initialize.
    private float _curiosity = 1f;

    #endregion

    #region Properties

    // A cat can only leap while wandering or stalking, never twice.
    public bool CanPounce => _state == CatState.Wander || _state == CatState.Stalk;

    // True while the cat is after the dot. Stalking cats only keep away from other stalking cats.
    public bool IsStalking => _state == CatState.Stalk;

    #endregion

    #region Events

    // The shape of a Rescued listener: no parameters, returns nothing.
    public delegate void RescuedEvent();

    // Raised at the rescue moment, when the cat bursts into hearts. The spawner listens and passes it on.
    public event RescuedEvent Rescued;

    // The shape of a Finished listener: one parameter, the cat that is done.
    public delegate void FinishedEvent(Cat cat);

    // Raised when the cat's time on screen is over, rescued or not. The spawner listens and puts the cat back in its pool.
    public event FinishedEvent Finished;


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
    /// Gives the cat what it needs to live and rolls its personality.
    /// CatSpawner calls this every time the cat comes out of the pool, so one cat object is initialized many times.
    /// </summary>
    /// <param name="laser">The laser pointer to watch.</param>
    /// <param name="coat">Which colour and pictures to draw.</param>
    /// <param name="playArea">The rectangle to wander in.</param>
    /// <param name="heartBurst">Throws the hearts when this cat is rescued.</param>
    /// <param name="cats">Every cat on the map right now. The cat reads it to keep away from the others.</param>
    public void Initialize(LaserPointer laser, CatCoat coat, PlayArea playArea, HeartBurst heartBurst, IReadOnlyList<Cat> cats)
    {
        _laser = laser;
        _coat = coat;
        _playArea = playArea;
        _heartBurst = heartBurst;
        _cats = cats;

        // Random.Range with floats gives any number between the two, so no two cats are quite alike.
        _speedFactor = Random.Range(_speedRange.x, _speedRange.y);
        _restFactor = Random.Range(_restRange.x, _restRange.y);
        _curiosity = Random.Range(_curiosityRange.x, _curiosityRange.y);

        // A cat from the pool has lived before, and it still holds what its last life left behind.
        // Set it back to what a newly created cat starts with: no timer running, not napping,
        // not waiting at the dot, and facing right.
        _timer = 0f;
        _isNapping = false;
        _isWaitingAtDot = false;
        _body.FaceLeft(false);

        _isNewArrival = true;
        _state = CatState.Wander;
        PickWanderTarget();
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
        _isNapping = false;

        // Remember where the leap starts, and start counting its time from zero.
        _leapStart = transform.position;
        _leapTime = 0f;

        // Turn toward the dot before taking off. With the dot straight above or below, the cat keeps facing the way it was.
        float sideways = point.x - transform.position.x;

        if (Mathf.Abs(sideways) > 0.01f)
        {
            _body.FaceLeft(sideways < 0f);
        }

        _body.Play(_coat.Leap, _restFramesPerSecond, false);
    }

    /// <summary>
    /// Makes a cat that has just appeared on the map start with a rest instead of a run across the map.
    /// CatSpawner calls this right after Initialize, for cats that do not walk in from an edge.
    /// </summary>
    public void SettleIn()
    {
        _isNewArrival = false;
        StartResting();
    }

    /// <summary>
    /// Whether the cat can get to a point in a straight line without crossing the ground a building stands on.
    /// The cat uses it to choose where to walk; LaserPointer uses it to choose which cats may leap.
    /// </summary>
    /// <param name="point">Where the cat would go.</param>
    /// <returns>True if the way is clear.</returns>
    public bool CanReach(Vector3 point)
    {
        // The cat's position is its feet, so the footprints can be asked about it directly.
        // Vector2 is a point with only x and y, which is what 2D physics works with.
        Vector2 feetNow = transform.position;
        Vector2 feetThere = point;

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
    /// Wander: walk somewhere, rest for a while, walk somewhere else. Switches to Stalk when the dot comes close.
    /// </summary>
    private void TickWander()
    {
        if (DotIsNear(NoticeRadius()))
        {
            StartStalking();
            return;
        }

        // Resting: count the rest down, then choose somewhere new to go.
        if (_timer > 0f)
        {
            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                PickWanderTarget();
            }

            return;
        }

        MoveTowards(_target, _moveSpeed);

        if (HasReached(_target))
        {
            StartResting();
        }
    }

    /// <summary>
    /// Stalk: creep toward the dot, then wait next to it with the tail swishing.
    /// Goes back to Wander when the dot moves away, hides behind a building or switches off.
    /// </summary>
    private void TickStalk()
    {
        // 1.2x the notice radius on the way out, so a cat at the edge does not flip between states every frame.
        if (!DotIsNear(NoticeRadius() * 1.2f))
        {
            LoseInterest();
            return;
        }

        // Make room first: step away from any stalking cat that stands too close. Creeping or waiting, it is the same step.
        StepAwayFromNeighbours();

        float distance = Vector3.Distance(transform.position, _laser.Position);

        // Close enough: start waiting. Only stop waiting once the dot has moved a quarter further away,
        // so a dot that trembles at the edge does not make the cat twitch between two poses.
        if (distance <= _stopDistance)
        {
            _isWaitingAtDot = true;
        }
        else if (distance > _stopDistance * 1.25f)
        {
            _isWaitingAtDot = false;
        }

        // A cat with another cat in its way waits where it is, exactly like a cat that has reached the dot.
        // Without this, the cats at the back would keep creeping forward and squash the ones at the front.
        if (_isWaitingAtDot || IsBlocked())
        {
            // Watch the dot with the tail swishing twice as fast as usual: ready to pounce.
            _body.FaceLeft(_laser.Position.x < transform.position.x);
            _body.Play(_coat.TailSwish, _restFramesPerSecond * 2f, true);
            return;
        }

        _body.Play(_coat.Creep, _restFramesPerSecond, false);
        MoveTowards(_laser.Position, _stalkSpeed);
    }

    /// <summary>
    /// Pounce: fly to the clicked point in a fixed time, hold the landing pose briefly, then burst into hearts.
    /// </summary>
    private void TickPounce()
    {
        // Mathf.Max picks the bigger number, so a leap time of 0 in the Inspector cannot cause a division by zero.
        float leapSeconds = Mathf.Max(_leapSeconds, 0.01f);

        // The cat is still in the air.
        if (_leapTime < leapSeconds)
        {
            _leapTime += Time.deltaTime;

            // How much of the leap is done: 0 at take-off, 1 at landing. Clamp01 keeps the number between 0 and 1.
            float progress = Mathf.Clamp01(_leapTime / leapSeconds);

            // Lerp gives a point on the line between two positions: 0 is the first, 0.5 is halfway, 1 is the second.
            transform.position = Vector3.Lerp(_leapStart, _target, progress);
            return;
        }

        // The cat has landed.
        _body.Play(_coat.Creep, _restFramesPerSecond, false);

        _timer -= Time.deltaTime;

        if (_timer > 0f)
        {
            return;
        }

        BurstIntoHearts();
    }

    /// <summary>
    /// The rescue moment: leaves a burst of hearts where the cat is and sends the cat back to the pool.
    /// </summary>
    private void BurstIntoHearts()
    {
        // Guard: the spawner gave no heart burst. Do what the cat did before: trot off the edge.
        if (_heartBurst == null)
        {
            StartLeaving();
            return;
        }

        // The cat's position is on the ground, so the burst starts a little higher, at the middle of the cat.
        Vector3 middle = transform.position + new Vector3(0f, BodyHeight, 0f);

        // The burst is an object in the scene now. Nothing is created here: we only ask it to throw its hearts.
        _heartBurst.Play(middle);

        // Tell the spawner this cat was rescued. "?." means "only if someone is listening".
        Rescued?.Invoke();

        // The cat is done. It is not destroyed: the spawner hears this and puts the cat back in the pool.
        // "this" is the cat that is running this code.
        Finished?.Invoke(this);
    }

    /// <summary>
    /// Leave: trot to the nearest edge; once there, the cat goes back to the pool.
    /// </summary>
    private void TickLeave()
    {
        MoveTowards(_target, _leaveSpeed);

        if (!HasReached(_target))
        {
            return;
        }

        // Off the map and out of sight: done. The spawner puts the cat back in the pool.
        Finished?.Invoke(this);
    }

    /// <summary>
    /// Chooses where to walk next: usually a short stroll nearby, sometimes a run to anywhere on the map.
    /// </summary>
    private void PickWanderTarget()
    {
        _isNapping = false;

        // A new cat always starts with a long trip, so cats spread over the map instead of bunching at the edges.
        // "||" means "or". Random.value is a random number from 0 to 1.
        bool longTrip = _isNewArrival || Random.value < _longTripChance;

        _target = RandomFreePoint(longTrip);

        // Guard: no clear path turned up, so the target is where the cat already is. Rest again and try later.
        if (HasReached(_target))
        {
            StartResting();
            return;
        }

        _isNewArrival = false;

        if (longTrip)
        {
            // A long trip is a run: faster feet and faster pictures.
            _moveSpeed = _runSpeed * _speedFactor;
            _body.Play(_coat.Walk, _walkFramesPerSecond * 2f, false);
        }
        else
        {
            _moveSpeed = _wanderSpeed * _speedFactor;
            _body.Play(_coat.Walk, _walkFramesPerSecond, false);
        }
    }

    /// <summary>
    /// Chooses one of four ways to rest, each with its own picture and its own length.
    /// </summary>
    private void StartResting()
    {
        _isNapping = false;

        // Random.value is a random number from 0 to 1. Each "if" takes a slice of that range,
        // and the size of the slice is the chance: 0 to 0.3 is 30%, 0.3 to 0.6 is 30%, and so on.
        float roll = Random.value;

        if (roll < 0.3f)
        {
            // Stand and look around.
            Rest(_coat.Stand, false, _standSeconds);
        }
        else if (roll < 0.6f)
        {
            // Sit down.
            Rest(_coat.Sit, false, _sitSeconds);
        }
        else if (roll < 0.85f)
        {
            // Crouch and swish the tail up and down.
            Rest(_coat.TailSwish, true, _tailSwishSeconds);
        }
        else
        {
            // Lie down for a nap.
            Rest(_coat.Lie, false, _napSeconds);
            _isNapping = true;
        }
    }

    /// <summary>
    /// Shows a resting picture and starts the rest timer.
    /// </summary>
    /// <param name="frames">The pictures to show.</param>
    /// <param name="backAndForth">True to play the pictures to the end and back again.</param>
    /// <param name="seconds">X is the shortest rest, Y the longest.</param>
    private void Rest(Sprite[] frames, bool backAndForth, Vector2 seconds)
    {
        _body.Play(frames, _restFramesPerSecond, backAndForth);

        // A lazy cat rests longer, a restless one shorter.
        float length = Random.Range(seconds.x, seconds.y) * _restFactor;

        // Mathf.Max picks the bigger number: a rest is never shorter than a tenth of a second.
        _timer = Mathf.Max(length, 0.1f);
    }

    /// <summary>
    /// Switches to Stalk.
    /// </summary>
    private void StartStalking()
    {
        _state = CatState.Stalk;
        _isNapping = false;
        _isWaitingAtDot = false;
    }

    /// <summary>
    /// Back to Wander after the dot went away. The cat sits for a moment first, the way a cat does when its toy disappears.
    /// </summary>
    private void LoseInterest()
    {
        _state = CatState.Wander;
        Rest(_coat.Sit, false, _standSeconds);
    }

    /// <summary>
    /// Switches to Leave, heading for the nearest edge.
    /// </summary>
    private void StartLeaving()
    {
        _state = CatState.Leave;
        _target = _playArea.NearestExit(transform.position);
        _body.Play(_coat.Walk, _walkFramesPerSecond * 2f, false);
    }

    /// <summary>
    /// How far away this cat notices the dot right now.
    /// </summary>
    /// <returns>A distance in world units.</returns>
    private float NoticeRadius()
    {
        float radius = _noticeRadius * _curiosity;

        // A napping cat only wakes up for a dot that comes close.
        if (_isNapping)
        {
            radius *= 0.5f;
        }

        return radius;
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
        float sideways = target.x - transform.position.x;

        // Only turn when the target is clearly to one side. Going straight up or down, the cat keeps facing the way it was.
        if (Mathf.Abs(sideways) > 0.01f)
        {
            _body.FaceLeft(sideways < 0f);
        }

        // MoveTowards steps at most speed x deltaTime toward the target and never overshoots it.
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
    /// <summary>
    /// Moves the cat one frame's worth away from the stalking cats that stand inside its personal space.
    /// </summary>
    private void StepAwayFromNeighbours()
    {
        Vector3 push = PushFromNeighbours();

        // Guard: nobody is too close, so there is nothing to step away from.
        if (push == Vector3.zero)
        {
            return;
        }

        // ClampMagnitude shortens an arrow that is longer than 1 and leaves a shorter one alone.
        // A cat squeezed by five neighbours then steps aside no faster than a cat squeezed by one.
        push = Vector3.ClampMagnitude(push, 1f);

        // Speed x time = distance, the same sum as in MoveTowards. The push gives the direction.
        Vector3 destination = transform.position + push * _stepAsideSpeed * Time.deltaTime;

        // Guard: never step off the map or onto a building to make room.
        if (!_playArea.Contains(destination) || !CanReach(destination))
        {
            return;
        }

        transform.position = destination;
    }

    /// <summary>
    /// Adds up one "step away" arrow for every stalking cat that stands inside this cat's personal space.
    /// </summary>
    /// <returns>The direction to step in. Longer when the neighbours are closer; zero when nobody is too close.</returns>
    private Vector3 PushFromNeighbours()
    {
        // Start with no push at all, then add one arrow per neighbour.
        Vector3 push = Vector3.zero;

        for (int index = 0; index < _cats.Count; index++)
        {
            Cat other = _cats[index];

            // Guard: a cat does not push itself, and a cat that is not after the dot is left alone.
            if (other == this || !other.IsStalking)
            {
                continue;
            }

            // One position minus another gives the arrow from the second to the first.
            // This one starts at the other cat and ends at this cat, so it points away from the other cat.
            Vector3 away = transform.position - other.transform.position;

            // magnitude is the length of an arrow. Here that is how far apart the two cats are.
            float distance = away.magnitude;

            // Guard: far enough apart, so no push from this neighbour.
            if (distance >= _personalSpace)
            {
                continue;
            }

            // Two cats on exactly the same spot have no "away" direction, so take a random one.
            if (distance < 0.001f)
            {
                Vector2 anyWay = Random.insideUnitCircle;
                away = new Vector3(anyWay.x, anyWay.y, 0f);
            }

            // 1 when the two cats are on top of each other, 0 at the edge of the personal space: the closer, the harder the push.
            float strength = 1f - distance / _personalSpace;

            // normalized is the same arrow with a length of 1: only its direction is left.
            // Times the strength, it becomes this neighbour's share of the push.
            push += away.normalized * strength;
        }

        return push;
    }

    /// <summary>
    /// Whether another stalking cat stands between this cat and the dot, close enough to be in the way.
    /// </summary>
    /// <returns>True if the cat should wait where it is.</returns>
    private bool IsBlocked()
    {
        // The arrow from this cat to the dot, cut down to a length of 1: the way this cat wants to go.
        Vector3 toDot = (_laser.Position - transform.position).normalized;

        for (int index = 0; index < _cats.Count; index++)
        {
            Cat other = _cats[index];

            // Guard: a cat is not in its own way, and a cat that is not after the dot is left alone.
            if (other == this || !other.IsStalking)
            {
                continue;
            }

            // The arrow from this cat to the other one.
            Vector3 toOther = other.transform.position - transform.position;

            // Guard: too far away to be in the way.
            if (toOther.magnitude > _personalSpace * BlockedReach)
            {
                continue;
            }

            // The dot product of two arrows of length 1 says how alike their directions are:
            // 1 for the same direction, 0 for a right angle, -1 for opposite directions.
            // Above the limit, the other cat stands between this cat and the dot.
            if (Vector3.Dot(toDot, toOther.normalized) > AheadLimit)
            {
                return true;
            }
        }

        return false;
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
    /// Picks a random point the cat can walk straight to without crossing a building.
    /// </summary>
    /// <param name="anywhere">True for anywhere on the map, false for a short step from where the cat is.</param>
    /// <returns>A point to walk to, or the cat's own position when no such point turned up.</returns>
    private Vector3 RandomFreePoint(bool anywhere)
    {
        // Try up to 20 random points and take the first one with a clear path.
        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector3 point;

            if (anywhere)
            {
                point = _playArea.RandomPointInside();
            }
            else
            {
                // Random.insideUnitCircle is a random point inside a circle of radius 1. Times the stroll radius, it is a random step.
                Vector2 step = Random.insideUnitCircle * _strollRadius;
                point = transform.position + new Vector3(step.x, step.y, 0f);
            }

            // Guard: a step can land outside the map. "continue" jumps to the next try.
            if (!_playArea.Contains(point))
            {
                continue;
            }

            if (CanReach(point))
            {
                return point;
            }
        }

        // Twenty misses in a row: stay put. PickWanderTarget sees that and lets the cat rest again.
        return transform.position;
    }

    #endregion
}