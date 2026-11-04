using UnityEngine;

public class Producer : MonoBehaviour
{

[SerializeField] private GameState _gameState;
[SerializeField] private double _catsPerSecond;

    private void Update()
    {
        Tick();
    }

    private void Tick()
    {
        if (_catsPerSecond <= 0)
        {
            return;
        }

        _gameState.AddCats(_catsPerSecond * Time.deltaTime);
    }

    public void AddRate(double catsPerSecond)
    {
        _catsPerSecond += catsPerSecond;
    }

}
