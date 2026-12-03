using UnityEngine;

/// <summary>
/// Makes sprites overlap the way they would in real life: whatever is lower on the screen is closer
/// to the viewer, so it is drawn in front. Put this on every cat and every building.
/// It works by setting the SpriteRenderer's Order in Layer from the y position of the sprite's bottom edge.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class YSorter : MonoBehaviour
{
    #region Serialized Fields

    // Tick for things that never move (buildings): the order is worked out once. Leave unticked for cats.
    [SerializeField] private bool _isStatic;

    // Fine tuning: moves the sorting point up (+) or down (-) from the sprite's bottom edge, in world units.
    [SerializeField] private float _offset;

    #endregion

    #region Private Fields

    // How many order steps one world unit is worth. 100 means two objects 0.01 units apart still sort correctly.
    private const int StepsPerUnit = 100;

    // The renderer whose order we set.
    private SpriteRenderer _spriteRenderer;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Finds the SpriteRenderer on this object.
    /// </summary>
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Sets the order once at the start. For a static object this is the only time.
    /// </summary>
    private void Start()
    {
        ApplyOrder();
    }
    /// <summary>
    /// LateUpdate runs every frame after all Update methods, so a cat has already moved this frame
    /// and GrowIn has already set this frame's size. It only delegates.
    /// </summary>
    private void LateUpdate()
    {
        SortIfNeeded();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Works out the order from the sprite's bottom edge and gives it to the renderer.
    /// </summary>
    private void ApplyOrder()
    {
        // bounds is the box around the sprite in the world; min.y is its lowest point: the "feet".
        float feetY = _spriteRenderer.bounds.min.y + _offset;

        // Lower on the screen (smaller y) must be drawn later (bigger order), so the sign is flipped.
        // Example: feet at y = 2 gives -200, feet at y = -1 gives 100. 100 is bigger, so it is in front.
        _spriteRenderer.sortingOrder = -Mathf.RoundToInt(feetY * StepsPerUnit);
    }
    /// <summary>
    /// Works the order out again when it can have changed: every frame for a moving object,
    /// and only after a change of position or size for a static one.
    /// </summary>
    private void SortIfNeeded()
    {
        // A cat moves all the time, so it is sorted every frame.
        if (!_isStatic)
        {
            ApplyOrder();
            return;
        }

        // Guard: a static object that has not moved or changed size since the last look keeps its order.
        // hasChanged is a flag on every Transform. Unity sets it to true when the position, rotation or scale is written.
        if (!transform.hasChanged)
        {
            return;
        }

        ApplyOrder();

        // Unity never sets the flag back by itself. False means "seen", so the next change shows up again.
        transform.hasChanged = false;
    }

    #endregion
}
