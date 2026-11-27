using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// The rules for helpers: which ones exist, how many are owned, what they produce in total, and buying.
/// Holds one HelperState per HelperDefinition in its list.
/// Other scripts read Helpers and TotalCatsPerSecond, and call CanAfford and TryBuy.
/// </summary>
public class HelperManager : MonoBehaviour
{
    #region Serialized Fields

    // The script that owns the Love we spend.
    [SerializeField] private GameState _gameState;

    // Drag every Helper Definition asset here, cheapest first. 
    // A List<T> is an array that can grow.
    [SerializeField] private List<HelperDefinition> _definitions = new List<HelperDefinition>();

    #endregion

    #region Private Fields

    // One runtime state per definition, built in Awake. 
    // "readonly" means the list itself is never swapped for another.
    private readonly List<HelperState> _helpers = new List<HelperState>();

    #endregion

    #region Events

    // A delegate is a type that describes a method: which parameters it takes and what it returns.
    // This one describes "a method with no parameters that returns nothing".
    public delegate void ChangedEvent();

    // Raised after every purchase.
    // An event is a list of methods that fit the delegate type written in front of its name.
    // Other scripts can only add themselves (+=) or remove themselves (-=). Only this class can raise it.
    public event ChangedEvent Changed;

    // The same shape again, under its own name. If Bought ever needs to say which helper was bought,
    // only this line and the listeners of Bought change.
    public delegate void BoughtEvent();

    // Raised only when the player buys a helper. Changed also fires when an upgrade changes the numbers,
    // so anything that reacts to a purchase alone, like the purr, listens here instead.
    public event BoughtEvent Bought;

    #endregion

    #region Public Properties

    // The states, readable but not editable by other scripts (IReadOnlyList has no Add or Remove).
    public IReadOnlyList<HelperState> Helpers => _helpers;

    // Sum of every helper's production. A full property with a get block, because it needs a loop.
    public double TotalCatsPerSecond
    {
        get
        {
            double total = 0;
            // foreach visits every item in the list, one at a time, calling it "helper" inside the loop.
            foreach (var helper in _helpers)
            {
                total += helper.CatsPerSecond;
            }
            return total;
        }
    }

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object is loaded, before any script's Start.
    /// Building the states here means HelperListUI can safely read Helpers in its Start.
    /// </summary>
    private void Awake()
    {
        BuildStates();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Checks whether the player has enough Love for the next copy of a helper. 
    /// Does not spend anything.
    /// </summary>
    /// <param name="helper">The helper to check.</param>
    /// <returns>True if Love is at least the helper's next cost.</returns>
    public bool CanAfford(HelperState helper)
    {
        return _gameState.Love >= helper.NextCost;
    }

    /// <summary>
    /// Buys one copy of a helper if the player can afford it, then tells listeners something changed.
    /// The cost is read BEFORE AddOne, because NextCost goes up the moment Owned does.
    /// </summary>
    /// <param name="helper">The helper to buy.</param>
    /// <returns>True if a copy was bought; false if the player could not afford it.</returns> 
    public bool TryBuy(HelperState helper)
    {
        // Guard clause: TrySpendLove only takes the Love when there is enough.
        if (!_gameState.TrySpendLove(helper.NextCost))
        {
            return false;
        }

        helper.AddOne();

        // Raise the event, if anyone is listening.
        // "?." means: only call Invoke if someone has subscribed; with no subscribers the event is null.
        Changed?.Invoke(); 

        // Tell the listeners that care about purchases only.
        Bought?.Invoke();
        return true;
    }

    /// <summary>
    /// Finds the runtime state for a definition, so upgrades can target a helper by its asset.
    /// </summary>
    /// <param name="definition">The helper asset to look for.</param>
    /// <returns>Its state, or null if the definition is not in this manager's list.</returns>
    public HelperState GetState(HelperDefinition definition)
    {
        foreach (HelperState helper in _helpers)
        {
            if (helper.Definition == definition)
            {
                return helper;
            }
        }

        return null;
    }
    
    /// <summary>
    /// Raises Changed for something that altered helpers from outside, such as UpgradeManager rebuilding
    /// multipliers, so every HelperRow refreshes its numbers.
    /// </summary>
    public void NotifyChanged()
    {
        Changed?.Invoke();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Creates one fresh HelperState (zero owned) for every definition in the list.
    /// </summary>
    private void BuildStates()
    {
        // Clear the list in case this is called more than once.
        _helpers.Clear();

        // For each definition, make a state and add it to the list.
        foreach (var definition in _definitions)
        {
            _helpers.Add(new HelperState(definition));
        }
    }

    #endregion
    
}
