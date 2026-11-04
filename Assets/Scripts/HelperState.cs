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

    #region Public Properties

    // The asset this state belongs to.
    public HelperDefinition Definition => _definition;

    // The number of copies the player owns.
    public int Owned => _owned;

    // Cost of the NEXT copy, recalculated every time it is read: base × growth^owned, rounded up to whole Love.
    public double NextCost => Math.Ceiling(_definition.BaseCost * Math.Pow(_definition.CostGrowth, _owned));

    // What this helper produces in total: copies owned × rate per copy.
    public double CatsPerSecond => _owned * _definition.BaseRate;

    #endregion

    #region Public Methods

    /// <summary>
    /// Records one more copy. Only HelperManager calls this, after the Love has been paid. "++" adds 1.
    /// </summary>
    public void AddOne()
    {
        _owned++;
    }

    #endregion

}
