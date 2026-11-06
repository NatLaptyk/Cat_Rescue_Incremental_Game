using UnityEngine;

/// <summary>
/// The rectangle of the world where cats live and the laser works, in world units.
/// One object in the scene holds it so the laser, the spawner and every cat agree on the same edges.
/// Draws itself as a green box in the Scene view so you can size it by eye.
/// </summary>
public class PlayArea : MonoBehaviour
{
    #region Serialized Fields

    // x and y are the bottom-left corner; width and height extend up and to the right.
    [SerializeField] private Rect _area = new Rect(-3.5f, -5f, 7f, 8f);

    // How far outside the left or right edge cats spawn and leave.
    [SerializeField] private float _edgeMargin = 1.5f;

    #endregion

    #region Properties

    // The rectangle itself, for anyone who needs the raw numbers.
    public Rect Area => _area;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls OnDrawGizmos in the editor only, every time the Scene view repaints. It only delegates.
    /// </summary>
    private void OnDrawGizmos()
    {
        DrawArea();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Whether a world position is inside the play area.
    /// </summary>
    /// <param name="position">A world position; only x and y matter.</param>
    /// <returns>True if the point is inside the rectangle.</returns>
    public bool Contains(Vector3 position)
    {
        return _area.Contains(position);
    }

    /// <summary>
    /// A random point inside the play area, for cats to wander to.
    /// </summary>
    /// <returns>A world position with z = 0.</returns>
    public Vector3 RandomPointInside()
    {
        // Random.Range(min, max) with floats gives any value between the two.
        float x = Random.Range(_area.xMin, _area.xMax);
        float y = Random.Range(_area.yMin, _area.yMax);

        return new Vector3(x, y, 0f);
    }

    /// <summary>
    /// A random point just outside the left or right edge, where a cat can appear or disappear unseen.
    /// </summary>
    /// <returns>A world position with z = 0.</returns>
    public Vector3 RandomEdgePoint()
    {
        // Random.value is a float from 0 to 1, so this is a coin flip.
        bool leftSide = Random.value < 0.5f;

        // "condition ? a : b" is a one-line if: a when the condition is true, b when it is false.
        float x = leftSide ? _area.xMin - _edgeMargin : _area.xMax + _edgeMargin;
        float y = Random.Range(_area.yMin, _area.yMax);

        return new Vector3(x, y, 0f);
    }

    /// <summary>
    /// The exit point nearest to a position: straight left or straight right, just past the edge.
    /// </summary>
    /// <param name="position">Where the cat is now.</param>
    /// <returns>A world position with z = 0.</returns>
    public Vector3 NearestExit(Vector3 position)
    {
        bool leftIsCloser = position.x < _area.center.x;
        float x = leftIsCloser ? _area.xMin - _edgeMargin : _area.xMax + _edgeMargin;

        return new Vector3(x, position.y, 0f);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Draws the rectangle as a green wire box in the Scene view. Gizmos never show in the Game view or a build.
    /// </summary>
    private void DrawArea()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_area.center, _area.size);
    }

    #endregion
}
