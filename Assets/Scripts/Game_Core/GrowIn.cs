using UnityEngine;

/// <summary>
/// Makes an object grow from nothing to its full size when it appears, so it does not just blink into view.
/// Put it on the root of a prefab. It switches itself off when the growing is done.
/// </summary>
public class GrowIn : MonoBehaviour
{
    #region Serialized Fields

    // How long the growing takes, in seconds.
    [SerializeField] private float _seconds = 0.25f;

    #endregion

    #region Private Fields

    // Seconds since the object appeared.
    private float _time;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls OnEnable when the object appears. Starts at size zero.
    /// </summary>
    private void OnEnable()
    {
        _time = 0f;
        transform.localScale = Vector3.zero;
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        Grow();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Scales the object up a little more each frame, then switches this component off.
    /// </summary>
    private void Grow()
    {
        _time += Time.deltaTime;

        // How much of the growing is done: 0 at the start, 1 at the end.
        // Mathf.Max keeps the divisor above zero, and Clamp01 keeps the result between 0 and 1.
        float progress = Mathf.Clamp01(_time / Mathf.Max(_seconds, 0.01f));

        // Vector3.one is (1, 1, 1), which is full size. Lerp gives the size that far along from zero to full.
        transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, progress);

        // Guard: still growing.
        if (progress < 1f)
        {
            return;
        }

        // The job is done. A component with "enabled" off no longer gets Update calls.
        enabled = false;
    }

    #endregion
}