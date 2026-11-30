using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// The store room for hearts. Nobody creates or destroys a heart any more: HeartBurst and HeartRain borrow
/// hearts from here with Get, and every heart comes back by itself when its time is up.
/// A heart in the pool is switched off, not destroyed, so the next Get can use it again.
/// One HeartPool sits in the scene for the whole game.
/// </summary>
public class HeartPool : MonoBehaviour
{
    #region Serialized Fields

    // The Heart prefab to copy when the pool has no free heart left.
    [SerializeField] private Heart _heartPrefab;

    // The most switched-off hearts the pool keeps for later. A heart that comes back when the pool is full is destroyed.
    [SerializeField] private int _maxFreeHearts = 10000;

    #endregion

    #region Private Fields

    // Unity's ready-made pool. ObjectPool<Heart> reads "a pool of Hearts", the way List<CatCoat> is a list of coats.
    private ObjectPool<Heart> _pool;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads, before the first frame. It only delegates.
    /// </summary>
    private void Awake()
    {
        CreatePool();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Hands out a heart: a free one from the pool, or a new one when the pool has none left.
    /// Whoever asks must call Launch on the heart next.
    /// </summary>
    /// <param name="position">Where the heart starts, in world units.</param>
    /// <returns>A heart that is switched on and placed, ready for Launch.</returns>
    public Heart Get(Vector3 position)
    {
        Heart heart = _pool.Get();
        heart.transform.position = position;

        return heart;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Creates the pool and tells it which of our methods does which job.
    /// </summary>
    private void CreatePool()
    {
        // The pool keeps the list of free hearts, but it does not know how to make a heart, how to switch one
        // on and off, or how to get rid of one. So we hand it four of our methods, one for each job.
        // The word before each colon is the pool's name for that setting; after the colon comes our value.
        // The method names have no brackets after them: we hand over the method itself, we do not call it here.
        _pool = new ObjectPool<Heart>(
            createFunc: CreateHeart,
            actionOnGet: OnTakenFromPool,
            actionOnRelease: OnReturnedToPool,
            actionOnDestroy: DestroyHeart,
            // In the Editor, report an error if the same heart is put back twice.
            collectionCheck: true,
            // How much room the pool's list starts with. It grows by itself; no heart is created here.
            defaultCapacity: 10,
            // Mathf.Max picks the bigger number: the pool refuses a size of 0, so a 0 in the Inspector becomes 1.
            maxSize: Mathf.Max(_maxFreeHearts, 1));
    }

    /// <summary>
    /// Called by the pool when someone asks for a heart and none is free. Makes one more heart.
    /// </summary>
    /// <returns>The new heart.</returns>
    private Heart CreateHeart()
    {
        // Instantiate(prefab, parent): the heart becomes a child of this object, which keeps the Hierarchy tidy.
        Heart heart = Instantiate(_heartPrefab, transform);

        // Listen to this heart once, here, where it is made. It will be used again and again,
        // and one "+=" is enough for all of its lives.
        heart.Finished += OnHeartFinished;

        return heart;
    }

    /// <summary>
    /// Called by the pool every time a heart goes out, new or used. Switches the heart on.
    /// </summary>
    /// <param name="heart">The heart that is going out.</param>
    private void OnTakenFromPool(Heart heart)
    {
        heart.gameObject.SetActive(true);
    }

    /// <summary>
    /// Called by the pool every time a heart comes back. Switches the heart off:
    /// it is no longer drawn and its Update no longer runs, but it still exists.
    /// </summary>
    /// <param name="heart">The heart that came back.</param>
    private void OnReturnedToPool(Heart heart)
    {
        heart.gameObject.SetActive(false);
    }

    /// <summary>
    /// Called by the pool when a heart comes back and the pool already holds Max Free Hearts.
    /// A heart that does not fit is destroyed for real.
    /// </summary>
    /// <param name="heart">The heart the pool has no room for.</param>
    private void DestroyHeart(Heart heart)
    {
        Destroy(heart.gameObject);
    }

    /// <summary>
    /// Called by a heart's Finished event. Puts the heart back in the pool.
    /// </summary>
    /// <param name="heart">The heart whose time is up.</param>
    private void OnHeartFinished(Heart heart)
    {
        _pool.Release(heart);
    }

    #endregion
}
