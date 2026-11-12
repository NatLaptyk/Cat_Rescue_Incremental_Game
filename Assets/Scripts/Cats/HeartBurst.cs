using UnityEngine;

/// <summary>
/// A burst of hearts. As soon as it appears it throws out a handful of hearts in random directions,
/// each with a random heart picture, then removes itself. The hearts live on by themselves.
/// </summary>
public class HeartBurst : MonoBehaviour
{
    #region Serialized Fields

    // The Heart prefab to copy for every heart.
    [SerializeField] private Heart _heartPrefab;

    // The heart pictures. One is picked at random for each heart.
    [SerializeField] private Sprite[] _heartSprites;

    // How many hearts one burst throws out.
    [SerializeField] private int _heartCount = 8;

    // Slowest a heart can fly out, in world units per second.
    [SerializeField] private float _minSpeed = 1.5f;

    // Fastest a heart can fly out, in world units per second.
    [SerializeField] private float _maxSpeed = 3.5f;

    // An extra push upward for every heart, so the burst rises before it sprinkles down.
    [SerializeField] private float _upwardBoost = 1.5f;

    // Shortest life of a heart, in seconds.
    [SerializeField] private float _minLifetime = 0.5f;

    // Longest life of a heart, in seconds.
    [SerializeField] private float _maxLifetime = 0.9f;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Start once, on the first frame the burst exists. Throws the hearts, then removes the burst.
    /// </summary>
    private void Start()
    {
        SpawnHearts();

        // The burst's job is done. The hearts are not its children, so they are not destroyed with it.
        Destroy(gameObject);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Creates every heart of the burst.
    /// </summary>
    private void SpawnHearts()
    {
        // Guard: nothing to copy, or no pictures to show.
        if (_heartPrefab == null || _heartSprites.Length == 0)
        {
            return;
        }

        // A "for" loop repeats its body a set number of times: i counts 0, 1, 2... up to _heartCount - 1.
        for (int i = 0; i < _heartCount; i++)
        {
            SpawnOneHeart();
        }
    }

    /// <summary>
    /// Creates one heart with a random picture, direction, speed and lifetime.
    /// </summary>
    private void SpawnOneHeart()
    {
        Heart heart = Instantiate(_heartPrefab, transform.position, Quaternion.identity);

        // Random.Range with whole numbers excludes the max, so this is always a valid index.
        Sprite sprite = _heartSprites[Random.Range(0, _heartSprites.Length)];

        // insideUnitCircle is a random point inside a circle of radius 1.
        // ".normalized" stretches it to length 1, which makes it a pure direction.
        Vector2 direction = Random.insideUnitCircle.normalized;

        // Random.Range with decimals (f) includes both ends.
        float speed = Random.Range(_minSpeed, _maxSpeed);

        // Direction times speed is velocity. Then push every heart up a little.
        Vector3 velocity = direction * speed;
        velocity.y += _upwardBoost;

        float lifetime = Random.Range(_minLifetime, _maxLifetime);

        heart.Launch(sprite, velocity, lifetime);
    }

    #endregion
}

