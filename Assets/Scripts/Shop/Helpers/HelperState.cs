using System;

/// <summary>
/// The runtime state of one helper: which definition it is and how many copies the player owns.
/// A plain C# class, not a MonoBehaviour: it never goes on a GameObject, which also makes it easy to save later.
/// Math.Pow(a, b) is a to the power of b; Math.Ceiling rounds up to the next whole number.
/// </summary>
public class HelperState
{

    #region Private Fields

    // "readonly" means this can only be set in the constructor; a state never changes which helper it is.
    private readonly HelperDefinition _definition;

    // How many copies the player owns right now.
    private int _owned;
    
    // Product of every purchased upgrade that targets this helper. Rebuilt from scratch by UpgradeManager.ApplyAll.
    private double _upgradeMultiplier = 1;

    // Bonus from upgrades.
    public double UpgradeMultiplier => _upgradeMultiplier;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the state for one helper with zero copies owned.
    /// </summary>
    /// <param name="definition">The asset that holds this helper's name and numbers.</param>
    public HelperState(HelperDefinition definition)
    {
        _definition = definition;

    }

    #endregion

    #region Properties

    // The asset this state belongs to.
    public HelperDefinition Definition => _definition;

    // The number of copies the player owns.
    public int Owned => _owned;

    // Cost of the NEXT copy, recalculated every time it is read: base × growth^owned, rounded up to whole Love.
    public double NextCost => Math.Ceiling(_definition.BaseCost * Math.Pow(_definition.CostGrowth, _owned));

    // Milestone bonus, derived from Owned alone: multiplier^(owned / every). Nothing is stored, so it can never be stale.
    public double MilestoneMultiplier
    {
        get
        {
            // Guard: a definition with MilestoneEvery 0 would divide by zero; treat it as "no milestones".
            if (_definition.MilestoneEvery <= 0)
            {
                return 1;
            }

            // Integer division drops the remainder: 0-24 gives 0, 25-49 gives 1, 50-74 gives 2.
            int milestonesReached = _owned / _definition.MilestoneEvery;

            return Math.Pow(_definition.MilestoneMultiplier, milestonesReached);
        }
    }

    // Everything that multiplies this helper, in one number, for the UI.
    public double TotalMultiplier => MilestoneMultiplier * _upgradeMultiplier;

    // What ONE copy produces: the rate per copy x every bonus.
    // The number of copies owned is not in this sum,
    // so the shop can show it before the first purchase.
    public double CatsPerSecondEach => _definition.BaseRate * TotalMultiplier;

    // What this helper produces in total: copies owned x what one copy produces.
    public double CatsPerSecond => _owned * CatsPerSecondEach;

    #endregion

    #region Public Methods

    /// <summary>
    /// Records one more copy. Only HelperManager calls this, after the Love has been paid. "++" adds 1.
    /// </summary>
    public void AddOne()
    {
        _owned++;
    }

        /// <summary>
    /// Puts the upgrade bonus back to x1. UpgradeManager.ApplyAll calls this on every helper before re-applying the purchased upgrades.
    /// </summary>
    public void ResetUpgradeMultiplier()
    {
        _upgradeMultiplier = 1;
    }

    /// <summary>
    /// Multiplies the upgrade bonus by one purchased upgrade's factor. Only called from UpgradeManager.ApplyAll, right after a reset.
    /// </summary>
    /// <param name="factor">The upgrade's multiplier, e.g. 2.</param>
    public void ApplyUpgradeMultiplier(double factor)
    {
        _upgradeMultiplier *= factor;
    }

    #endregion

}
