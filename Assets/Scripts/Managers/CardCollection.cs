using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The rules for cat cards: which special cards exist, which ones the player owns, and handing out a new one.
/// The set of owned cards is the only stored fact. Other scripts ask IsOwned, call TryAwardNewCard
/// and listen to CardAdded.
/// </summary>
public class CardCollection : MonoBehaviour
{
    #region Serialized Fields

    // Every special card that exists. Drag each Cat Card asset here.
    [SerializeField] private List<CatCard> _cards = new List<CatCard>();

    #endregion

    #region Private Fields

    // A HashSet is a bag with no duplicates and a fast "is this in here?" check (Contains).
    private readonly HashSet<CatCard> _owned = new HashSet<CatCard>();

    #endregion

    #region Events

    // The shape of a CardAdded listener: one parameter, the card the player just got.
    public delegate void CardAddedEvent(CatCard card);

    // Raised when the player gets a new card, with the card. The pop-up listens here.
    public event CardAddedEvent CardAdded;

    #endregion

    #region Properties

    // How many cards the player owns.
    public int OwnedCount => _owned.Count;

    // How many cards exist.
    public int TotalCount => _cards.Count;

    #endregion

    #region Public Methods

    /// <summary>
    /// Whether the player owns a card.
    /// </summary>
    /// <param name="card">The card to check.</param>
    /// <returns>True if it is in the collection.</returns>
    public bool IsOwned(CatCard card)
    {
        return _owned.Contains(card);
    }

    /// <summary>
    /// Gives the player one random card they do not have yet, and tells the listeners.
    /// </summary>
    /// <returns>True if a card was given; false if the player already owns every card.</returns>
    public bool TryAwardNewCard()
    {
        // Make a list of the cards the player is still missing.
        List<CatCard> missing = new List<CatCard>();

        foreach (CatCard card in _cards)
        {
            // Skip empty slots in the list and cards that are already owned. "||" means "or".
            if (card == null || _owned.Contains(card))
            {
                continue;
            }

            missing.Add(card);
        }

        // Guard: nothing left to give.
        if (missing.Count == 0)
        {
            return false;
        }

        // Random.Range with whole numbers excludes the max, so this is always a valid index.
        CatCard chosen = missing[Random.Range(0, missing.Count)];

        _owned.Add(chosen);

        // "?." means "only if someone is listening". The card travels with the event.
        CardAdded?.Invoke(chosen);

        return true;
    }

    #endregion
}