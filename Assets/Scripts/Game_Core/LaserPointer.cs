using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// The player's cursor in the world: moves the red dot to the mouse every frame, and on a click
/// rescues cats at click power times a pounce multiplier for every cat close enough to leap.
/// This replaces the Rescue button; GameState.Click is the single place the click's maths lives.
/// </summary>
public class LaserPointer : MonoBehaviour
{
    #region Serialized Fields

    // The script that owns the numbers.
    [SerializeField] private GameState _gameState;

    // The rectangle where the laser works.
    [SerializeField] private PlayArea _playArea;

    // The red dot sprite that follows the mouse.
    [SerializeField] private SpriteRenderer _dot;

    // The object every cat is parented under, so we can find the cats near the dot.
    [SerializeField] private Transform _catContainer;

    // How close a cat must be to the dot to pounce when you click, in world units (about 60 px).
    [SerializeField] private float _pounceRadius = 0.6f;

    // Click multiplier by number of pouncing cats: index 0 = no cats, 1 = one cat... The last entry covers "that many or more".
    [SerializeField] private double[] _pounceMultipliers = { 1, 3, 3.5, 4, 4.5 };

    #endregion

    #region Private Fields

    // Cached in Awake; Camera.main searches the scene every time, so we do it once.
    private Camera _camera;

    // Whether the dot is inside the play area and not over a UI panel this frame.
    private bool _isOn;

    #endregion

    #region Events

    // The shape of a Pounced listener: one parameter, the number of cats that leapt.
    public delegate void PouncedEvent(int pouncingCats);

    // Raised after a click that made at least one cat pounce, with the number of cats. Zoomies (Lesson 21) listens here.
    public event PouncedEvent Pounced;

    // The shape of a Clicked listener: two parameters, and here they have names.
    public delegate void ClickedEvent(Vector3 position, double loveGained);

    // Raised after every click, with where the dot was and how much Love the click paid out.
    // ClickFeedback listens here to show the floating "+X Love".
    public event ClickedEvent Clicked;

    #endregion

    #region Properties

    // Where the dot is right now, in world units.
    public Vector3 Position => _dot.transform.position;

    // False when the mouse is outside the play area or over the UI, so cats ignore it.
    public bool IsOn => _isOn;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Caches the camera.
    /// </summary>
    private void Awake()
    {
        _camera = Camera.main;
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates: move the dot, then look for a click.
    /// </summary>
    private void Update()
    {
        MoveDot();
        HandleClick();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Puts the dot under the mouse. Mouse.current is the Input System's mouse; its position is in screen pixels,
    /// and ScreenToWorldPoint converts pixels to world units through the camera.
    /// </summary>
    private void MoveDot()
    {
        // Guard: no mouse plugged in, nothing to follow.
        if (Mouse.current == null)
        {
            _isOn = false;
            _dot.enabled = false;
            return;
        }

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = _camera.ScreenToWorldPoint(screenPosition);

        // The camera sits at z = -10, so the converted point is at z = -10 too; cats live at z = 0.
        worldPosition.z = 0f;
        _dot.transform.position = worldPosition;

        _isOn = _playArea.Contains(worldPosition) && !IsPointerOverUI();

        // Hide the dot while it is off, so it does not glow through the shop panels.
        _dot.enabled = _isOn;
    }

    /// <summary>
    /// Rescues cats when the left button goes down this frame and the dot is on.
    /// wasPressedThisFrame is true for exactly one frame per click, so holding the button does nothing extra.
    /// </summary>
    private void HandleClick()
    {
        if (!_isOn)
        {
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Click();
    }

    /// <summary>
    /// One click: count the cats within pounce range, look up the multiplier, pay out, and make those cats leap.
    /// </summary>
    private void Click()
    {
        // GetComponentsInChildren finds every Cat under the container, in a new array each call. Clicks are rare, so that is fine.
        Cat[] cats = _catContainer.GetComponentsInChildren<Cat>();
        int pouncing = 0;

        foreach (Cat cat in cats)
        {
            // "continue" skips the rest of this loop body and moves on to the next cat.
            if (!cat.CanPounce)
            {
                continue;
            }

            // Vector3.Distance is the straight-line distance between two points.
            if (Vector3.Distance(cat.transform.position, Position) > _pounceRadius)
            {
                continue;
            }

            // Skip cats that would have to leap through a building to get to the dot.
            if (!cat.CanReach(Position))
            {
                continue;
            }

            cat.PounceAt(Position);
            pouncing++;
        }

        // Click now returns the Love it paid out. Keep it, so we can tell the listeners.
        double loveGained = _gameState.Click(PounceMultiplier(pouncing));
        // "?." means "only if someone is listening". Two values travel with the event: where and how much.
        Clicked?.Invoke(Position, loveGained);

        // Guard: no cats, no event.
        if (pouncing == 0)
        {
            return;
        }

        Pounced?.Invoke(pouncing);
    }

    /// <summary>
    /// Looks up the multiplier for a number of pouncing cats, using the last entry for anything past the end of the table.
    /// </summary>
    /// <param name="pouncingCats">How many cats leapt on this click.</param>
    /// <returns>The multiplier to apply to click power.</returns>
    private double PounceMultiplier(int pouncingCats)
    {
        // Guard: an empty table in the Inspector would crash the lookup; treat it as "no multiplier".
        if (_pounceMultipliers.Length == 0)
        {
            return 1;
        }

        // Mathf.Min picks the smaller of the two, so 7 cats still read the last entry.
        int index = Mathf.Min(pouncingCats, _pounceMultipliers.Length - 1);

        return _pounceMultipliers[index];
    }

    /// <summary>
    /// Whether the mouse is over a UI element that blocks clicks (the shop panels, the HUD).
    /// </summary>
    /// <returns>True when a click here would be meant for the UI, not the cats.</returns>
    private bool IsPointerOverUI()
    {
        // Guard: no EventSystem in the scene means no UI to be over.
        if (EventSystem.current == null)
        {
            return false;
        }

        return EventSystem.current.IsPointerOverGameObject();
    }

    #endregion
}
