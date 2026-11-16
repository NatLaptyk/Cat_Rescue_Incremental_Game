using UnityEngine;

/// <summary>
/// Builds the upgrade shop: spawns one UpgradeRow per definition under a Vertical Layout Group.
/// Runs in Start, after every Awake, so both managers are ready.
/// </summary>
public class UpgradeListUI : MonoBehaviour
{
    #region Serialized Fields

    // The manager whose upgrades we show.
    [SerializeField] private UpgradeManager _upgrades;

    // The helper manager, passed to each row so it can react to unlocks.
    [SerializeField] private HelperManager _helpers;

    // The UI_UpgradeRow prefab from the Project window.
    [SerializeField] private UpgradeRow _rowPrefab;

    // The object with the Vertical Layout Group; spawned rows become its children.
    [SerializeField] private Transform _container;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Start once, before the first frame and after all Awake calls. It only delegates.
    /// </summary>
    private void Start()
    {
        BuildRows();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Spawns and binds one row per upgrade, in the order the manager lists them.
    /// </summary>
    private void BuildRows()
    {
        foreach (UpgradeDefinition upgrade in _upgrades.Definitions)
        {
            UpgradeRow row = Instantiate(_rowPrefab, _container);

            row.Bind(_upgrades, _helpers, upgrade);
        }
    }

    #endregion
}