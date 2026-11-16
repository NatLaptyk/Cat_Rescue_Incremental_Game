using UnityEngine;

/// <summary>
/// The designer-facing data for one KIND of helper (Volunteer, Backyard Feeder, ...).
/// A ScriptableObject is a data file that lives in the Project window, not in a scene,
/// so designers edit the numbers in the Inspector and the code never needs to change.
/// [CreateAssetMenu] adds "Create > Cat Rescue > Helper Definition" to the Project window's right-click menu.
/// </summary>

[CreateAssetMenu(fileName = "Helper_New", menuName = "Cat Rescue/Helper Definition")]
public class HelperDefinition : ScriptableObject
{
    #region Serialized Fields

    // The name shown in the shop.
    [SerializeField] private string _displayName = "Volunteer";

    // One line shown in the tooltip on the icon bar. [TextArea] gives the Inspector a bigger box to type in.
    [SerializeField, TextArea] private string _description = "Rescues cats while you are busy.";

    // Cost of the very first copy, in Love.
    [SerializeField] private double _baseCost = 15;

    // How much dearer each copy is than the one before. 1.15 means 15% more every time.
    [SerializeField] private double _costGrowth = 1.15;

    // Cats per second that ONE copy rescues.
    [SerializeField] private double _baseRate = 0.1;

    // Every this many copies owned, the helper's production multiplies (25 means at 25, 50, 75...).
    [SerializeField] private int _milestoneEvery = 25;

    // The multiplier applied at each milestone. 2 means x2 at 25, x4 at 50, x8 at 75.
    [SerializeField] private double _milestoneMultiplier = 2;

    // The small picture shown on the icon bar.
    [SerializeField] private Sprite _icon;

    #endregion

    #region Public Properties

    // Read-only access for the code; only the Inspector can change the values.
    public string DisplayName => _displayName;

    // The one-line description.
    public string Description => _description;

    // Cost of the first copy.
    public double BaseCost => _baseCost;

    // Cost multiplier per copy.
    public double CostGrowth => _costGrowth;

    // Cats per second per copy.    
    public double BaseRate => _baseRate;

    // Copies between milestones.
    public int MilestoneEvery => _milestoneEvery;

    // Multiplier per milestone.
    public double MilestoneMultiplier => _milestoneMultiplier;

    // The small picture for the icon bar.
    public Sprite Icon => _icon;

    #endregion
}
