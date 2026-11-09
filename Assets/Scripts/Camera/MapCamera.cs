using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the 2D camera around the map. The scroll wheel zooms toward the mouse,
/// and holding the right or middle mouse button grabs the map and drags it ("grabby hand").
/// The camera never shows anything outside the map.
/// DefaultExecutionOrder(-100) makes this run before other scripts each frame,
/// so the laser dot is placed with the camera's new position, not last frame's.
/// </summary>

[DefaultExecutionOrder(-100)]
[RequireComponent (typeof(Camera))]
public class MapCamera : MonoBehaviour
{
    #region Serialize Fields

    [Header("Map")]
    //The background sprite, the camera may not lok past its edges.
    [SerializeField] private SpriteRenderer _map;

    [Header("Zoom")]
    //The closest the camera can zoom in.
    //Size = half the screen's height in world units.
    [SerializeField] private float _minSize = 2f; 

    //The farthest camera can zoom out. 
    //The map's own size can lower this further.
    [SerializeField] private float _maxSize = 8f;

    //How much one notch of the wheel zooms. 
    //1.15 = 15% per notch.
    [SerializeField] private float _zoomStep = 1.15f;

    [Header("Grab cursor")]
    //A closed-paw picture shown while dragging.
    //In its import settings, Texture Type must be "Cursor".
    [SerializeField] private Texture2D _grabCursor; 

    //The pixel of the cursor picture that counts as "the mouse position" - the middle of the paw sprite.
    [SerializeField] private Vector2 _grabCursorHotspot = new Vector2 (16f, 16f);

    #endregion

    #region Private Fields

    //The camera component on the same GameObject
    private Camera _camera; 

    //While dragging: the world point that was under the mouse whan the drag started.
    private Vector3 _grabWorldPoint;

    //True while the pan button is held after starting a drag on the map.
    private bool _isPanning; 

    #endregion

    #region Public Fields

    ///<summary>
    /// True while player is dragging the map.
    /// Other scripts (the laser script) can read this.
    /// </summary>
    public bool IsPanning => _isPanning;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. 
    /// Finds the Camera on this GameObject.
    /// </summary>
    private void Awake()
    {
        _camera = GetComponent<Camera>();

        //Guard: zooming with orthographicSize only works on an orthographic (2D) camera.
        if (!_camera.orthographic)
        {
            Debug.LogWarning("MapCamera needs the camera's Projection set to Orthographic.");
        }
    }

    /// <summary>
    /// Fits the starting view inside the map, in case the scene starts zoomed out too far.
    /// </summary>
    private void Start()
    {
        _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, _minSize, MaxSizeForMap());
        ClampToMap();
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates: zoom first, then pan.
    /// </summary>
    private void Update()
    {
        //Guard: no mouse plugged in, nothing to do.
        if (Mouse.current == null)
        {
            return;
        }

        HandleZoom();
        HandlePan();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Zooms one step per wheel notch, keeping the point under the mouse in the same place on screen.
    /// </summary>
    private void HandleZoom()
    {
        //The wheel's movement this frame. 
        //Positive = rolled away from you (zoom in), negative = toward you.
        float scroll = Mouse.current.scroll.ReadValue().y;

        //Guard: the wheel did not move.
        if (scroll == 0f)
        {
            return;
        }

        //Guard: scrolling over the shop should scroll the shop, not the map.
        if (IsPointerOverUI())
        {
            return;
        }

        // 1. Which world point is under the mouse before the zoom?
        Vector3 before = MouseWorldPosition();

        // 2. Zoom in (smaller size) or out (bigger size) by one step.
        // Only the direction of the scroll is used, because one notch is 120 on some mice and 1 on others.
        float size = _camera.orthographicSize;
        if (scroll > 0f)
        {
            size /= _zoomStep;
        }
        else
        {
            size *= _zoomStep;
        }

        _camera.orthographicSize = Mathf.Clamp(size, _minSize, MaxSizeForMap());

        // 3. Which world point is under the mouse now? Move the camera by the difference,
        // so the point we started with is back under the mouse.
        Vector3 after = MouseWorldPosition();
        transform.position += before - after;

        ClampToMap();
    }

    /// <summary>
    /// Starts, continues and stops a drag of the map.
    /// </summary>
    private void HandlePan()
    {
        //The button went down this frame over the map (not over the UI): start grabbing.
        if (PanButtonPressedThisFrame() && !IsPointerOverUI())
        {
            StartPan();
        }

        //Guard: not dragging.
        if (!_isPanning)
        {
            return;
        }

        //Guard: the button was let go. Stop dragging.
        if (!PanButtonHeld())
        {
            StopPan();
            return;
        }

        //Move the camera so the grabbed point is back under the mouse.
        //Example: you grabbed the map at x = 5 and moved the mouse right; the mouse is now over x = 7.
        //The camera moves by 5 - 7 = -2 (left), so the map slides right with your hand
        //and x = 5 is under the mouse again.
        Vector3 current = MouseWorldPosition();
        transform.position += _grabWorldPoint - current;

        ClampToMap();
    }

    /// <summary>
    /// Remembers the grabbed point and shows the closed-hand cursor.
    /// </summary>
    private void StartPan()
    {
        _isPanning = true;
        _grabWorldPoint = MouseWorldPosition();

        //Guard: no cursor picture assigned. Keep the normal cursor.
        if (_grabCursor == null)
        {
            return;
        }

        Cursor.SetCursor(_grabCursor, _grabCursorHotspot, CursorMode.Auto);
    }

    /// <summary>
    /// Ends the drag and puts the default cursor back.
    /// </summary>
    private void StopPan()
    {
        _isPanning = false;

        // null means "the default cursor from Project Settings" (the paw).
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    /// <summary>
    /// Whether the right or middle button went down this frame.
    /// </summary>
    /// <returns>True for exactly one frame per press.</returns>
    private bool PanButtonPressedThisFrame()
    {
        return Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.middleButton.wasPressedThisFrame;
    }

    /// <summary>
    /// Whether the right or middle button is being held down.
    /// </summary>
    /// <returns>True every frame the button stays down.</returns>
    private bool PanButtonHeld()
    {
        return Mouse.current.rightButton.isPressed || Mouse.current.middleButton.isPressed;
    }

    /// <summary>
    /// The point in the world that is under the mouse right now.
    /// </summary>
    /// <returns>A world position with z set to 0, the plane the map and cats live on.</returns>
    private Vector3 MouseWorldPosition()
    {
        Vector3 point = _camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        //ScreenToWorldPoint gives the camera's z (-10). Set it to 0 so adding differences
        //to the camera's position never changes the camera's own z.
        point.z = 0f;
        return point;
    }

    /// <summary>
    /// The biggest size that still fits inside the map, so the view never shows past its edges.
    /// </summary>
    /// <returns>The smaller of the Inspector maximum and what the map allows.</returns>
    private float MaxSizeForMap()
    {
        //Guard: no map assigned. Only the Inspector limit applies.
        if (_map == null)
        {
            return _maxSize;
        }

        Bounds bounds = _map.bounds;

        //extents = half the map's width and height in world units.
        //The view's half height is the size, so the size may be at most half the map's height.
        float fitHeight = bounds.extents.y;

        //The view's half width is size × aspect, so the size may be at most half the map's width ÷ aspect.
        float fitWidth = bounds.extents.x / _camera.aspect;

        return Mathf.Min(_maxSize, fitHeight, fitWidth);
    }

    /// <summary>
    /// Pushes the camera back inside the map after a zoom or a pan.
    /// </summary>
    private void ClampToMap()
    {
        //Guard: no map assigned. The camera can go anywhere.
        if (_map == null)
        {
            return;
        }

        Bounds bounds = _map.bounds;
        float halfHeight = _camera.orthographicSize;
        float halfWidth = halfHeight * _camera.aspect;

        //The camera's centre may go no closer to an edge than half the view,
        //or the view would hang off the map.
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, bounds.min.x + halfWidth, bounds.max.x - halfWidth);
        position.y = Mathf.Clamp(position.y, bounds.min.y + halfHeight, bounds.max.y - halfHeight);
        transform.position = position;
    }

    /// <summary>
    /// Whether the mouse is over a UI element (the shop panels, the HUD).
    /// </summary>
    /// <returns>True when the mouse is meant for the UI, not the map.</returns>
    private bool IsPointerOverUI()
    {
        //Guard: no EventSystem in the scene means no UI to be over.
        if (EventSystem.current == null)
        {
            return false;
        }

        return EventSystem.current.IsPointerOverGameObject();
    }

    #endregion
}
