using UnityEngine;

/// <summary>
/// Builds the icon bar: one HelperIcon per helper, then one UpgradeIcon per upgrade,
/// under a Vertical Layout Group. The icon version of HelperListUI and UpgradeListUI.
/// It also hands every icon the shared tooltip box.
/// </summary>
public class ShopIconBar : MonoBehaviour
{
    #region Serialized Fields

    // The manager whose helpers we show.
    [SerializeField] private HelperManager _helpers;

    // The manager whose upgrades we show.
    [SerializeField] private UpgradeManager _upgrades;

    // The UI_HelperIcon prefab from the Project window.
    [SerializeField] private HelperIcon _helperIconPrefab;

    // The UI_UpgradeIcon prefab from the Project window.
    [SerializeField] private UpgradeIcon _upgradeIconPrefab;

    // The object with the layout group; spawned icons become its children.
    [SerializeField] private Transform _container;

    // The tooltip box in the scene. Every icon gets it, so they all share the one box.
    [SerializeField] private ShopTooltip _tooltip;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Start once, after all Awake calls, so both managers are ready. It only delegates.
    /// </summary>
    private void Start()
    {
        BuildIcons();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Spawns and binds one icon per helper, then one per upgrade, in the managers' order.
    /// </summary>
    private void BuildIcons()
    {
        foreach (HelperState helper in _helpers.Helpers)
        {
            HelperIcon icon = Instantiate(_helperIconPrefab, _container);
            icon.Bind(_helpers, helper, _tooltip);
        }

        foreach (UpgradeDefinition upgrade in _upgrades.Definitions)
        {
            UpgradeIcon icon = Instantiate(_upgradeIconPrefab, _container);
            icon.Bind(_upgrades, _helpers, upgrade, _tooltip);
        }
    }

    #endregion
}