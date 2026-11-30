using UnityEngine;

/// <summary>
/// Throws bursts of hearts. One HeartBurst sits in the scene for the whole game. Play throws a handful of hearts
/// from a point in random directions, each with a random heart picture.
/// The hearts are borrowed from the HeartPool and go back there by themselves.
/// </summary>
public class HeartBurst : MonoBehaviour
{
    #region Serialized Fields

    // The pool the hearts are borrowed from. Drag the HeartPool object from the Hierarchy here.
    [SerializeField] private HeartPool _heartPool;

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

    #region Public Methods

    /// <summary>
    /// Throws one burst of hearts. A stray calls this when it is rescued, the golden cat when it is caught.
    /// </summary>
    /// <param name="position">The point the hearts fly out from, in world units.</param>
    public void Play(Vector3 position)
    {
        // Guard: no pool to borrow from, or no pictures to show.
        if (_heartPool == null || _heartSprites.Length == 0)
        {
            return;
        }

        // A "for" loop repeats its body a set number of times: i counts 0, 1, 2... up to _heartCount - 1.
        for (int i = 0; i < _heartCount; i++)
        {
            ThrowOneHeart(position);
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Borrows one heart from the pool and launches it with a random picture, direction, speed and lifetime.
    /// </summary>
    /// <param name="position">Where the heart starts.</param>
    private void ThrowOneHeart(Vector3 position)
    {
        Heart heart = _heartPool.Get(position);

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


