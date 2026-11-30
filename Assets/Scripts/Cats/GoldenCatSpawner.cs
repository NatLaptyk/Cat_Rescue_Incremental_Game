using UnityEngine;

/// <summary>
/// Makes the golden cat rare: waits a long random time, lets one golden cat in at the edge of the map,
/// and only starts waiting again once that cat is gone. There is never more than one at a time.
/// </summary>
public class GoldenCatSpawner : MonoBehaviour
{
    #region Serialized Fields

    // The Cat_Golden prefab from the Project window.
    [SerializeField] private GoldenCat _goldenCatPrefab;

    // The gold coat asset: the pictures the golden cat is drawn with.
    [SerializeField] private CatCoat _coat;

    // The rectangle the golden cat runs around in.
    [SerializeField] private PlayArea _playArea;

    // The HeartBurst object in the scene. The golden cat is given it, to throw its hearts when it is caught.
    [SerializeField] private HeartBurst _heartBurst;

    // How long to wait for the next golden cat. X is the shortest wait, Y the longest, in seconds.
    [SerializeField] private Vector2 _waitSeconds = new Vector2(90f, 240f);

    #endregion

    #region Private Fields

    // Seconds until the next golden cat appears.
    private float _countdown;

    // The golden cat that is on the map right now. It is null when there is none.
    private GoldenCat _current;

    #endregion

    #region Properties

    // The golden cat on the map right now, or null. GoldenCatCatcher reads this to know what a click can hit.
    public GoldenCat Current => _current;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Start once, before the first frame. Starts the first wait.
    /// </summary>
    private void Start()
    {
        ResetCountdown();
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickSpawning();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Counts down while no golden cat is out. At zero, lets one in and starts the next wait.
    /// </summary>
    private void TickSpawning()
    {
        // Guard: a golden cat is still on the map. The countdown stands still until it is gone.
        // Unity makes a destroyed object equal to null, so this turns false by itself when the cat is caught or leaves.
        if (_current != null)
        {
            return;
        }

        _countdown -= Time.deltaTime;

        if (_countdown > 0f)
        {
            return;
        }

        Spawn();
        ResetCountdown();
    }

    /// <summary>
    /// Picks a random length for the next wait.
    /// </summary>
    private void ResetCountdown()
    {
        _countdown = Random.Range(_waitSeconds.x, _waitSeconds.y);
    }

    /// <summary>
    /// Creates the golden cat at a random point just outside the left or right edge.
    /// [ContextMenu] adds "Spawn Now" to this component's three-dot menu in the Inspector, for testing in Play mode.
    /// </summary>
    [ContextMenu("Spawn Now")]
    private void Spawn()
    {
        // Guard: the menu item also works while the game is not running. Do nothing then.
        if (!Application.isPlaying)
        {
            return;
        }

        // Guard: something is not dragged in on the Inspector.
        if (_goldenCatPrefab == null || _coat == null || _playArea == null)
        {
            return;
        }

        // Guard: one golden cat at a time.
        if (_current != null)
        {
            return;
        }

        Vector3 position = _playArea.RandomEdgePoint();

        // Instantiate(prefab, position, rotation, parent): the cat becomes a child of this object.
        _current = Instantiate(_goldenCatPrefab, position, Quaternion.identity, transform);
        _current.Initialize(_coat, _playArea, _heartBurst);
    }

    #endregion
}
