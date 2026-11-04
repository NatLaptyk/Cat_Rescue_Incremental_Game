using UnityEngine;

public class RescueButton : MonoBehaviour
{
    [SerializeField] private GameState _gameState;
    [SerializeField] private double _catsPerClick = 1.0f;

    public void OnRescueButtonClicked()
    {
        _gameState.AddCats(_catsPerClick);
    }
}
