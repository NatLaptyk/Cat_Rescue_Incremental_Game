using UnityEngine;

/// <summary>
/// The player's volume setting. Saved on the player's computer with PlayerPrefs, so it survives
/// closing the game and changing scenes. A static class: it is never attached to a GameObject.
/// </summary>
public static class VolumeSettings
{
    #region Fields

    // The name the setting is saved under. Never change it, or players lose their setting.
    private const string VolumeKey = "MasterVolumePercent";

    // The volume for a player who has never touched the setting.
    private const int DefaultPercent = 80;

    #endregion

    #region Properties

    /// <summary>
    /// The saved volume as a percentage, from 0 (silent) to 100 (full).
    /// GetInt returns the second value when nothing has been saved yet.
    /// </summary>
    public static int Percent => PlayerPrefs.GetInt(VolumeKey, DefaultPercent);

    #endregion

    #region Public Methods

    /// <summary>
    /// Saves a new volume and applies it straight away.
    /// </summary>
    /// <param name="percent">The new volume. Values below 0 or above 100 are pulled back into range.</param>
    public static void SetPercent(int percent)
    {
        // Clamp keeps a number between a minimum and a maximum.
        int clamped = Mathf.Clamp(percent, 0, 100);

        PlayerPrefs.SetInt(VolumeKey, clamped);

        // Save writes to disk now instead of waiting for the game to close.
        PlayerPrefs.Save();

        Apply();
    }

    /// <summary>
    /// Sets the game's master volume from the saved setting.
    /// The attribute makes Unity call this by itself when the game starts, before the first scene loads.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Apply()
    {
        // AudioListener.volume goes from 0 to 1, so 80% becomes 0.8. The "f" makes it a decimal division.
        AudioListener.volume = Percent / 100f;
    }

    #endregion
}
