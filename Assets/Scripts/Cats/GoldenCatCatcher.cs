using System;
using UnityEngine;

/// <summary>
/// Catches the golden cat. It listens to the laser's clicks; when a click lands on the golden cat,
/// it has the cat caught, starts the rain of hearts and tells its own listeners.
/// The laser knows nothing about golden cats; this script is the only link between the two.
/// </summary>
public class GoldenCatCatcher : MonoBehaviour
{
    #region Serialized Fields

    // The laser whose clicks we listen to.
    [SerializeField] private LaserPointer _laser;

    // The spawner that knows which golden cat is on the map right now.
    [SerializeField] private GoldenCatSpawner _spawner;

    // The rain of hearts to start on a catch.
    [SerializeField] private HeartRain _heartRain;

    // How close to the middle of the cat a click must be, in world units. A cat is about 0.35 wide.
    [SerializeField] private float _catchRadius = 0.5f;

    #endregion

    #region Events

    // The shape of a Caught listener: no parameters, returns nothing.
    public delegate void CaughtEvent();

    // Raised each time a golden cat is caught. The cat cards (Lesson 17) listen here.
    public event CaughtEvent Caught;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the laser.
    /// </summary>
    private void OnEnable()
    {
        _laser.Clicked += OnClicked;
    }

    /// <summary>
    /// Stops listening, so a disabled catcher is never called.
    /// </summary>
    private void OnDisable()
    {
        _laser.Clicked -= OnClicked;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the laser's Clicked event on every click. Checks whether the click hit the golden cat.
    /// </summary>
    /// <param name="position">Where the dot was when the player clicked.</param>
    /// <param name="loveGained">How much Love the click paid out. Not needed here.</param>
    private void OnClicked(Vector3 position, double loveGained)
    {
        GoldenCat cat = _spawner.Current;

        // Guard: no golden cat is on the map.
        if (cat == null)
        {
            return;
        }

        // Guard: the click was too far from the cat.
        if (Vector3.Distance(position, cat.Centre) > _catchRadius)
        {
            return;
        }

        cat.Catch();

        // The rain is optional. Without it the catch still counts.
        if (_heartRain != null)
        {
            _heartRain.Play();
        }

        // "?." means "only if someone is listening".
        Caught?.Invoke();
    }

    #endregion
}
