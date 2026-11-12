using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// A short text in the world, like "+3 Love", that drifts up, fades out and removes itself.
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

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Update once per frame. Moves the text up, fades it, and removes it when its time is up.
    /// </summary>
    private void Update()
    {
        _age += Time.deltaTime;

        // Guard: time is up.
        if (_age >= _lifetime)
        {
            Destroy(gameObject);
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
    /// Sets what the text says. Called right after the text is created.
    /// </summary>
    /// <param name="message">The words to show, for example "+3 Love".</param>
    public void Show(string message)
    {
        _text.text = message;
    }

    #endregion
}