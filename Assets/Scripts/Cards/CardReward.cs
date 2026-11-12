using UnityEngine;

/// <summary>
/// The golden cat's prize: each time a golden cat is caught, the player gets a new cat card.
/// The catcher knows nothing about cards and the collection knows nothing about golden cats;
/// this script is the only link between the two.
/// </summary>
public class CardReward : MonoBehaviour
{
    #region Serialized Fields

    // Tells us when a golden cat is caught.
    [SerializeField] private GoldenCatCatcher _catcher;

    // The collection the new card goes into.
    [SerializeField] private CardCollection _collection;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Starts listening to the catcher.
    /// </summary>
    private void OnEnable()
    {
        _catcher.Caught += OnGoldenCatCaught;
    }

    /// <summary>
    /// Stops listening, so a disabled CardReward is never called.
    /// </summary>
    private void OnDisable()
    {
        _catcher.Caught -= OnGoldenCatCaught;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the catcher's Caught event.
    /// </summary>
    private void OnGoldenCatCaught()
    {
        // The collection picks the card and raises CardAdded, which makes the pop-up appear.
        // When every card is already owned it returns false and nothing more happens.
        _collection.TryAwardNewCard();
    }

    #endregion
}