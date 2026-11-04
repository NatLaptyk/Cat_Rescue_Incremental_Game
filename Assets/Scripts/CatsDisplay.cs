using UnityEngine;
using TMPro;

public class CatsDisplay : MonoBehaviour
{
    /// <summary>
    /// The HUD: shows cats rescued, Love and cats per second.
    /// Refreshes every frame because these numbers change every frame, so an event would fire just as often.
    /// </summary>
    
    #region Serialized Fields

    // _catsText - shows the total cats rescued
    [SerializeField] private TMP_Text _catsText;

    //_loveText shows the Love.
    [SerializeField] private TMP_Text _loveText;
    
    // The cats-per-second text.
    [SerializeField] private TMP_Text _rateText;

    // The script that owns the numbers.
    [SerializeField] private GameState _gameState;

    // The script that knows the total cats per second.
    [SerializeField] private HelperManager _helpers;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame. 
    /// It only delegates; the logic lives in Refresh.
    /// </summary>
    private void Update()
    {
        Refresh();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Writes the current numbers into the texts.
    /// $"..." is an interpolated string: whatever is inside { } is calculated and inserted into the text.
    /// Math.Floor rounds DOWN, so we never show a cat the player does not fully have yet.
    /// ":N0" means thousands separators and no decimals (12,345); ":0.#" means at most one decimal (0.3, 2).
    /// </summary>
    private void Refresh()
    {
        _catsText.text = $"Cats: {Mathf.FloorToInt((float)_gameState.Cats):N0}";
        _loveText.text = $"Love: {Mathf.FloorToInt((float)_gameState.Love):N0}";

        // Guard: the HelperManager only exists from Lesson 2 on; without it, skip the rate line.
        if (_helpers == null)
        {
            return;
        }

        _rateText.text = $"{_helpers.TotalCatsPerSecond:0.#} cats/s";
    }

    #endregion


}
