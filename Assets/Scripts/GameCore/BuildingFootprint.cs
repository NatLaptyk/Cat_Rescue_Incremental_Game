using UnityEngine;

/// <summary>
/// Marks the ground a building stands on, so cats know where they may not walk.
/// It sizes the Box Collider 2D on this object by itself: as wide as the sprite, and a bit more than half
/// that width tall, measured up from the sprite's bottom edge. The roof stays free, so a cat can pass behind it.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class BuildingFootprint : MonoBehaviour
{
    #region Serialized Fields

    // How deep the footprint is, as a share of the sprite's width. Houses drawn with 30-degree edges always give 0.58.
    // Raise it to block more of the building. About 1.1 blocks all of it, so cats never go behind.
    [SerializeField] private float _depthRatio = 0.58f;

    // Extra room on every side, in world units, so a cat's body does not brush the walls. About half a cat's width.
    [SerializeField] private float _margin = 0.2f;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Reset in the editor at the moment you add this component, so the box appears already fitted.
    /// </summary>
    private void Reset()
    {
        FitToSprite();
    }

    /// <summary>
    /// Unity calls Awake when the object loads. Fits the box again, so the numbers in the Inspector always count in Play.
    /// </summary>
    private void Awake()
    {
        FitToSprite();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sizes and places the box collider over the bottom part of the sprite.
    /// ContextMenu adds "Fit To Sprite" to this component's three-dot menu, to refresh the box without pressing Play.
    /// </summary>
    [ContextMenu("Fit To Sprite")]
    private void FitToSprite()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        // Guard: no sprite assigned yet, so there is nothing to measure.
        if (spriteRenderer.sprite == null)
        {
            return;
        }

        // sprite.bounds is the box around the picture, measured from the object's own position.
        // A collider's size and offset are measured the same way, so the numbers can be used directly.
        Bounds bounds = spriteRenderer.sprite.bounds;

        float width = bounds.size.x + _margin * 2f;
        float depth = bounds.size.x * _depthRatio + _margin * 2f;

        // A trigger can be found by physics questions, but nothing bumps into it.
        box.isTrigger = true;
        box.size = new Vector2(width, depth);

        // offset is where the centre of the box sits: one margin below the sprite's bottom edge, then up half the depth.
        box.offset = new Vector2(bounds.center.x, bounds.min.y - _margin + depth / 2f);
    }

    #endregion
}