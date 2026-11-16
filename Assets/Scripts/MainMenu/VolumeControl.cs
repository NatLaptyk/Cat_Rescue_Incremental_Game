using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The volume row in Settings: a minus button, a plus button and a text showing the percentage.
/// It only shows and changes the setting; VolumeSettings is where the setting lives.
/// </summary>
public class VolumeControl : MonoBehaviour
{
    #region Serialized Fields

    // Lowers the volume by one step.
    [SerializeField] private Button _minusButton;

    // Raises the volume by one step.
    [SerializeField] private Button _plusButton;

    // Shows the current volume, for example "Volume: 80%".
    [SerializeField] private TMP_Text _valueText;

    // How much one click changes the volume, in percentage points.
    [SerializeField] private int _step = 10;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Runs every time the settings panel opens. Starts listening and shows the current volume.
    /// </summary>
    private void OnEnable()
    {
        _minusButton.onClick.AddListener(OnMinusClicked);
        _plusButton.onClick.AddListener(OnPlusClicked);

        Refresh();
    }

    /// <summary>
    /// Runs every time the settings panel closes. Stops listening.
    /// </summary>
    private void OnDisable()
    {
        _minusButton.onClick.RemoveListener(OnMinusClicked);
        _plusButton.onClick.RemoveListener(OnPlusClicked);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Called by the minus button.
    /// </summary>
    private void OnMinusClicked()
    {
        VolumeSettings.SetPercent(VolumeSettings.Percent - _step);
        Refresh();
    }

    /// <summary>
    /// Called by the plus button.
    /// </summary>
    private void OnPlusClicked()
    {
        VolumeSettings.SetPercent(VolumeSettings.Percent + _step);
        Refresh();
    }

    /// <summary>
    /// Shows the current volume and greys out a button that cannot go any further.
    /// </summary>
    private void Refresh()
    {
        int percent = VolumeSettings.Percent;

        _valueText.text = $"Volume: {percent}%";

        // No going below 0 or above 100.
        _minusButton.interactable = percent > 0;
        _plusButton.interactable = percent < 100;
    }

    #endregion
}
