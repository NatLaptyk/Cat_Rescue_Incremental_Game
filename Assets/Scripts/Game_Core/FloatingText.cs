using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// A short text in the world, like "+3 Love", that drifts up and fades out.
/// When its time is up it is not destroyed: it says so with the Finished event,
/// and the ClickFeedback that made it switches it off and keeps it for a later click.
/// </summary>
public class FloatingText : MonoBehaviour
{
    #region Serialized Fields

    // The TextMeshPro text on this same object.
    [SerializeField] private TMP_Text _text;

    // How fast the text drifts up, in world units per second.
    [SerializeField] private float _riseSpeed = 1.2f;

    // How long the text stays, in seconds.
    [SerializeField] private float _lifetime = 1f;

    #endregion

    #region Private Fields

    // How long the text has been on screen so far, in seconds.
    private float _age;

    #endregion

    #region Events

    // The shape of a Finished listener: one parameter, the text whose time is up.
    public delegate void FinishedEvent(FloatingText text);

    // Raised when the text's time is up. ClickFeedback listens and takes the text back.
    public event FinishedEvent Finished;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Moves the text up, fades it, and reports when its time is up.
    /// </summary>
    private void Update()
    {
        _age += Time.deltaTime;

        // Guard: time is up.
        if (_age >= _lifetime)
        {
            // "this" is the text that is running this code. "?." means "only if someone is listening".
            Finished?.Invoke(this);
            return;
        }

        // Vector3.up is (0, 1, 0): straight up.
        transform.position += Vector3.up * _riseSpeed * Time.deltaTime;

        // TMP texts have their own alpha: 1 = solid, 0 = invisible.
        _text.alpha = 1f - _age / _lifetime;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets what the text says and starts its life. ClickFeedback calls this right after it takes the text from the pool.
    /// </summary>
    /// <param name="message">The words to show, for example "+3 Love".</param>
    public void Show(string message)
    {
        _text.text = message;

        // A text from the pool has lived before: it is old and see-through. Make it new again.
        _age = 0f;
        _text.alpha = 1f;
    }

    #endregion
}