using UnityEngine;

/// <summary>
/// The manual way to rescue cats: one click of the UI button rescues _catsPerClick cats.
/// The Button component calls OnRescueButtonClicked through its On Click () list in the Inspector.
/// </summary>
public class RescueButton : MonoBehaviour
{
    #region Serialized Fields
    [SerializeField] private GameState _gameState;
    [SerializeField] private double _catsPerClick = 1.0f;

    #endregion

    #region Public Methods

    /// <summary>
    /// Rescues _catsPerClick cats. Public because the Button's On Click () list can only see public methods.
    /// </summary>
    public void OnRescueButtonClicked()
    {
        _gameState.AddCats(_catsPerClick);
    }

    #endregion
}