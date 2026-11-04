using UnityEngine;

/// <summary>
/// Turns the helpers' cats-per-second into actual rescued cats, a little every frame.
/// It does not know what a helper is; it only asks the HelperManager for the total rate.
/// </summary>
public class Producer : MonoBehaviour
{

    #region Serialized Fields
    // The script that owns the numbers.
    [SerializeField] private GameState _gameState;

    // The script that knows the total cats per second of all helpers.
    [SerializeField] private HelperManager _helpers;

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

    #region Private Methods

    /// <summary>
    /// Adds one frame's worth of production. Time.deltaTime is the length of the last frame in seconds
    /// (about 0.016 at 60 fps), so rate × deltaTime is exactly the slice of a second that just passed.
    /// </summary>
    private void Tick()
    {
        double catsPerSecond = _helpers.TotalCatsPerSecond;

        // Guard clause: nothing to produce yet, so leave early.
        if (catsPerSecond <= 0)
        {
            return;
        }

        _gameState.AddCats(catsPerSecond * Time.deltaTime);
    }

    #endregion

}
