using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Makes a UI Image clickable only where its picture is drawn, not in the see-through corners of its rectangle.
/// Put it on the area pieces of the map, so a click on one neighbourhood never lands on its neighbour.
/// The picture's texture needs Read/Write ticked in its import settings, or Unity reports an error.
/// </summary>
[RequireComponent(typeof(Image))]
public class ShapeClick : MonoBehaviour
{
    #region Serialized Fields

    // How solid a pixel must be to count as clicked: 0 is fully see-through, 1 is fully solid.
    [SerializeField] private float _minimumAlpha = 0.1f;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads. Tells the Image on this object to ignore clicks on see-through pixels.
    /// </summary>
    private void Awake()
    {
        Image image = GetComponent<Image>();

        // By default an Image is clickable over its whole rectangle. This makes it look at the pixel under the mouse first.
        image.alphaHitTestMinimumThreshold = _minimumAlpha;
    }

    #endregion
}