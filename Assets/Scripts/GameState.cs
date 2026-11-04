  using UnityEngine;
/// <summary>
/// Holds every number in the game:
/// Love - the currency, cats rescued this run, cats rescued across all runs, the global production multiplier.
/// Other scripts never write these fields directly, they go through AddCats and TrySpendLove,
/// so there is only one place where the numbers change, and we can easily add events or other logic there if we want to.
/// [SerializeField] is used so that we can see the values in the inspector for debugging, but other scripts should not write to them directly.
/// </summary>
public class GameState : MonoBehaviour
{
    #region Serialized Fields

    // double, not float: float keeps only about 7 significant digits and incremental numbers get far bigger.
    [SerializeField] private double _love;

    // Cats rescued in the current run. Resets to 0 on Adoption Day.
    [SerializeField] private double _cats;

    // Cats rescued over every run. Never resets; Forever Homes are calculated from it.
    [SerializeField] private double _lifetimeCats;

    // Multiplies every gain. 1.0 means no bonus; upgrades raise it later.
    [SerializeField] private double _multiplier = 1.0;

    #endregion

    #region Properties

    // Read-only access for other scripts. "=> _love" is short for "get { return _love; }".
    public double Love => _love;

    // Cats rescued this run.
    public double Cats => _cats;

    // Cats rescued in every run so far.
    public double LifetimeCats => _lifetimeCats;

    // The current global multiplier.
    public double Multiplier => _multiplier; 

    #endregion

    #region Public Methods

    /// <summary>
    /// Records rescued cats in this run's count and the lifetime count, and pays out the same amount of Love.
    /// Called by the click (RescueButton) and by the helpers' production (Producer) every frame.
    /// </summary>
    /// <param name="amount">Cats rescued before the multiplier. Can be a fraction, e.g. 0.016 for one frame of production.</param>
    public void AddCats(double amount)
    {
        double gained = amount * _multiplier;
        _cats += gained;
        _lifetimeCats += gained;

        // Example: Each cat gives 1 love
        _love += gained; 
    }

    /// <summary>
    /// Spends Love if there is enough. Every purchase in the game goes through here.
    /// </summary>
    /// <param name="cost">How much Love the purchase costs.</param>
    /// <returns>True if the Love was spent; false if the player could not afford it, in which case nothing changes.</returns>
   public bool TrySendLove(double cost)
    {
        // Guard clause: test what can go wrong first and leave early, so the normal path below stays flat.
        if (_love >= cost)
        {
            return false; // Not enough love to send
        }
        // "-=" means "subtract this from what is already there".
        _love -= cost;
        // Enough love to send
        return true;
    }

    #endregion

}
