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

    // Multiplies every gain, clicks and helpers alike. Set by UpgradeManager; 1.0 means no bonus.
    [SerializeField] private double _globalMultiplier = 1.0;

    // Multiplies clicks only. Set by UpgradeManager; 1.0 means no bonus.
    [SerializeField] private double _clickMultiplier = 1.0;

    // Cats one laser click rescues before any multiplier.
    [SerializeField] private double _catsPerClick = 1.0;

    #endregion

    #region Properties

    // Read-only access for other scripts. "=> _love" is short for "get { return _love; }".
    public double Love => _love;

    // Cats rescued this run.
    public double Cats => _cats;

    // Cats rescued in every run so far.
    public double LifetimeCats => _lifetimeCats;

    // The multiplier applied to everything.
    public double GlobalMultiplier => _globalMultiplier;

    // The extra multiplier applied to clicks only.
    public double ClickMultiplier => _clickMultiplier;

    #endregion

    #region Public Methods

    /// <summary>
    /// Replaces both multipliers with freshly computed values. Only UpgradeManager.ApplyAll calls this,
    /// and it always passes totals rebuilt from scratch, never "the old value times something".
    /// </summary>
    /// <param name="globalMultiplier">Product of every purchased global upgrade (1 if none).</param>
    /// <param name="clickMultiplier">Product of every purchased click upgrade (1 if none).</param>
    public void SetMultipliers(double globalMultiplier, double clickMultiplier)
    {
        _globalMultiplier = globalMultiplier;
        _clickMultiplier = clickMultiplier;
    }
        
    /// <summary>
    /// Spends Love if there is enough. Every purchase in the game goes through here.
    /// </summary>
    /// <param name="cost">How much Love the purchase costs.</param>
    /// <returns>True if the Love was spent; false if the player could not afford it, in which case nothing changes.</returns>
    public bool TrySpendLove(double cost)
    {
        // Guard clause: test what can go wrong first and leave early, so the normal path below stays flat.
        if (_love < cost)
        {
            return false; // Not enough love to send
        }
        // "-=" means "subtract this from what is already there".
        _love -= cost;
        // Enough love to send
        return true;
    }

    /// <summary>
    /// One laser click. The only place click maths lives: click power x click upgrades x the pounce multiplier.
    /// The global multiplier is applied inside AddCats, like every other gain.
    /// </summary>
    /// <param name="pounceMultiplier">From LaserPointer's table: 1 when no cat pounced, 3 for one cat, and so on.</param>
    /// <returns>How much Love this click paid out, so the screen can show "+X Love".</returns>
    public double Click(double pounceMultiplier)
    {
        return AddCats(_catsPerClick * _clickMultiplier * pounceMultiplier);
    }

    /// <summary>
    /// Records rescued cats in this run's count and the lifetime count, and pays out the same amount of Love.
    /// Called by the click (LaserPointer) and by the helpers' production (Producer) every frame.
    /// </summary>
    /// <param name="amount">Cats rescued before the multiplier. Can be a fraction, e.g. 0.016 for one frame of production.</param>
    /// <returns>The Love paid out, after the global multiplier.</returns>
    public double AddCats(double amount)
    {
        double gained = amount * _globalMultiplier;
        _cats += gained;
        _lifetimeCats += gained;

        // Example: Each cat gives 1 love
        _love += gained;

        // Hand the amount back to whoever called. A caller that does not need it (Producer) just ignores it.
        return gained;
    }

    #endregion

}
