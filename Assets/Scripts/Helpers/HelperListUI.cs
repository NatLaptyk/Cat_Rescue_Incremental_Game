using UnityEngine;

/// <summary>
/// Builds the shop: spawns one HelperRow per helper under a Vertical Layout Group, which stacks them.
/// Runs in Start, which Unity calls after every Awake, so HelperManager has already built its states.
/// </summary>
public class HelperListUI : MonoBehaviour
{
    #region Serialized Fields

    // The manager whose helpers we show.
    [SerializeField] private HelperManager _manager;

    // The UI_HelperRow prefab from the Project window (not an object in the scene).
    [SerializeField] private HelperRow _rowPrefab;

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
    /// Spawns and binds one row per helper, in the order the manager lists them.
    /// </summary>
    private void BuildRows()
    {
        foreach (HelperState helper in _manager.Helpers)
        {
            // Instantiate makes a copy of the prefab; the second argument makes it a child of the container.
            HelperRow row = Instantiate(_rowPrefab, _container);

            row.Bind(_manager, helper);
        }
    }

    #endregion
}