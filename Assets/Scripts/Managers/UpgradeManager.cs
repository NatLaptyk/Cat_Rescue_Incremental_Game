using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The rules for upgrades: which exist, which are bought, when each one shows, and what they multiply.
/// The set of purchased upgrades is the only stored fact; every multiplier is rebuilt from it by ApplyAll,
/// which is why saving, loading and Adoption Day only ever need to touch that set.
/// </summary>
public class UpgradeManager : MonoBehaviour
{
    #region Serialized Fields

    // The script that owns the Love we spend and the click/global multipliers we set.
    [SerializeField] private GameState _gameState;

    // The script that owns the helper states we multiply and whose counts unlock upgrades.
    [SerializeField] private HelperManager _helperManager;

    // Drag every Upgrade Definition asset here, in the order the shop should list them.
    [SerializeField] private List<UpgradeDefinition> _definitions = new List<UpgradeDefinition>();

    #endregion

    #region Private Fields

    // A HashSet is a bag with no duplicates and a fast "is this in here?" check (Contains).
    private readonly HashSet<UpgradeDefinition> _purchased = new HashSet<UpgradeDefinition>();

    #endregion

    #region Events

    // The shape of a Changed listener: no parameters, returns nothing.
    public delegate void ChangedEvent();

    // Raised after every purchase. Upgrade rows refresh (and hide themselves) when this fires.
    public event ChangedEvent Changed;

    // The shape of a Bought listener: no parameters, returns nothing.
    public delegate void BoughtEvent();

    // Raised when the player buys an upgrade. The purr listens here.
    public event BoughtEvent Bought;

    #endregion

    #region Properties

    // The definitions, readable but not editable by other scripts.
    public IReadOnlyList<UpgradeDefinition> Definitions => _definitions;

    #endregion

    #region Public Methods

    /// <summary>
    /// Whether the player already owns an upgrade.
    /// </summary>
    /// <param name="upgrade">The upgrade to check.</param>
    /// <returns>True if it has been bought this run.</returns>
    public bool IsPurchased(UpgradeDefinition upgrade)
    {
        return _purchased.Contains(upgrade);
    }

    /// <summary>
    /// Whether the upgrade's unlock condition is met: the player owns enough of its RequiredHelper.
    /// </summary>
    /// <param name="upgrade">The upgrade to check.</param>
    /// <returns>True if there is no requirement, or the requirement is met.</returns>
    public bool IsUnlocked(UpgradeDefinition upgrade)
    {
        // Guard: no required helper means always unlocked.
        if (upgrade.RequiredHelper == null)
        {
            return true;
        }

        HelperState required = _helperManager.GetState(upgrade.RequiredHelper);

        // Guard: the required helper is not in the HelperManager's list, so it can never be owned.
        if (required == null)
        {
            return false;
        }

        return required.Owned >= upgrade.RequiredOwned;
    }

    /// <summary>
    /// Whether the shop should show the upgrade right now: unlocked and not yet bought.
    /// </summary>
    /// <param name="upgrade">The upgrade to check.</param>
    /// <returns>True if the row should be visible.</returns>
    public bool IsAvailable(UpgradeDefinition upgrade)
    {
        return !IsPurchased(upgrade) && IsUnlocked(upgrade);
    }

    /// <summary>
    /// Checks whether the player has enough Love for an upgrade. Does not spend anything.
    /// </summary>
    /// <param name="upgrade">The upgrade to check.</param>
    /// <returns>True if Love is at least the upgrade's cost.</returns>
    public bool CanAfford(UpgradeDefinition upgrade)
    {
        return _gameState.Love >= upgrade.Cost;
    }

    /// <summary>
    /// Buys an upgrade if it is available and affordable, rebuilds every multiplier, then tells listeners.
    /// </summary>
    /// <param name="upgrade">The upgrade to buy.</param>
    /// <returns>True if it was bought; false if hidden, already owned or unaffordable.</returns>
    public bool TryBuy(UpgradeDefinition upgrade)
    {
        // Guard clause: a hidden or already-owned upgrade cannot be bought, even by a stray click.
        if (!IsAvailable(upgrade))
        {
            return false;
        }

        // Guard clause: TrySpendLove only takes the Love when there is enough.
        if (!_gameState.TrySpendLove(upgrade.Cost))
        {
            return false;
        }

        _purchased.Add(upgrade);
        ApplyAll();
        Changed?.Invoke();

        // Tell the listeners that care about purchases only.
        Bought?.Invoke();
        return true;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Rebuilds every multiplier from scratch out of the purchased set: start everything at x1,
    /// then multiply in each purchased upgrade. Never "old value x 2", so it can run any number of times
    /// (after a purchase, after a load, after a reset) and always land on the same answer.
    /// </summary>
    private void ApplyAll()
    {
        double globalMultiplier = 1;
        double clickMultiplier = 1;

        foreach (HelperState helper in _helperManager.Helpers)
        {
            helper.ResetUpgradeMultiplier();
        }

        foreach (UpgradeDefinition upgrade in _purchased)
        {
            // switch picks one branch by the enum value; break ends that branch.
            switch (upgrade.Effect)
            {
                case UpgradeEffect.ClickMultiplier:
                    clickMultiplier *= upgrade.Multiplier;
                    break;

                case UpgradeEffect.GlobalMultiplier:
                    globalMultiplier *= upgrade.Multiplier;
                    break;

                case UpgradeEffect.HelperMultiplier:
                    ApplyToHelper(upgrade);
                    break;
            }
        }

        _gameState.SetMultipliers(globalMultiplier, clickMultiplier);

        // Helper production changed without a helper being bought, so ask the HelperManager to refresh its rows.
        _helperManager.NotifyChanged();
    }

    /// <summary>
    /// Multiplies one helper's upgrade bonus by a HelperMultiplier upgrade's factor.
    /// </summary>
    /// <param name="upgrade">An upgrade whose Effect is HelperMultiplier.</param>
    private void ApplyToHelper(UpgradeDefinition upgrade)
    {
        HelperState target = _helperManager.GetState(upgrade.TargetHelper);

        // Guard: a definition with no (or a wrong) target helper does nothing rather than crashing.
        if (target == null)
        {
            return;
        }

        target.ApplyUpgradeMultiplier(upgrade.Multiplier);
    }

    #endregion
}