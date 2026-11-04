using UnityEngine;
using TMPro;

public class CatsDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text _catsText;
    [SerializeField] private TMP_Text _loveText;
    [SerializeField] private GameState _gameState;

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        _catsText.text = $"Cats: {Mathf.FloorToInt((float)_gameState.Cats):N0}";
        _loveText.text = $"Love: {Mathf.FloorToInt((float)_gameState.Love):N0}";  
    }


}
