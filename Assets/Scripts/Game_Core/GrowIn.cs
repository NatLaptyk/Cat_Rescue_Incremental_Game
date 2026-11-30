using UnityEngine;

/// <summary>
/// Makes an object grow from nothing to its full size when it appears, so it does not just blink into view.
/// Put it on the root of a prefab. It starts again every time the object is switched on,
/// so it also works for a cat that comes back out of the pool.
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

    // True once the object has reached its full size.
    private bool _isGrown;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls OnEnable every time the object is switched on: when it is created,
    /// and again each time it comes back out of a pool. Starts at size zero.
    /// </summary>
    private void OnEnable()
    {
        _time = 0f;
        _isGrown = false;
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
    /// Scales the object up a little more each frame until it is full size.
    /// </summary>
    private void Grow()
    {
        // Guard: already full size. Nothing to do until the object is switched off and on again.
        if (_isGrown)
        {
            return;
        }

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

        // The job is done. We do not write "enabled = false" here any more: a component that switches itself off
        // stays off when its object is switched back on, so OnEnable would never run again for a reused cat.
        _isGrown = true;
    }

    #endregion
}