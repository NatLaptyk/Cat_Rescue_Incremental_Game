using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Keeps strays coming: every so often, if fewer than the maximum are on screen, spawns a cat with a random coat.
/// Most cats appear somewhere on the map itself; a few still walk in from an edge.
/// The cats come from a pool: a cat that is done is switched off and used again for a later spawn,
/// so the game only ever creates as many cat objects as are on screen at the busiest moment.
/// It also passes on each cat's rescue moment as one event, CatRescued.
/// </summary>
public class CatSpawner : MonoBehaviour
{
    #region Serialized Fields

    // The Cat_Stray prefab from the Project window.
    [SerializeField] private Cat _catPrefab;

    // Every coat asset; one is picked at random per cat.
    [SerializeField] private List<CatCoat> _coats = new List<CatCoat>();

    // The laser the cats will watch.
    [SerializeField] private LaserPointer _laser;

    // The rectangle the cats live in.
    [SerializeField] private PlayArea _playArea;

    // The HeartBurst object in the scene. Every cat is given it, to throw its hearts when it is rescued.
    [SerializeField] private HeartBurst _heartBurst;

    // An empty object that the cats become children of.
    // Cats waiting in the pool stay under it too, switched off.
    [SerializeField] private Transform _container;

    // Never more than this many cats at once.
    [SerializeField] private int _maxCats = 6;

    // Shortest wait between spawns, in seconds.
    [SerializeField] private float _spawnIntervalMin = 1f;

    // Longest wait between spawns, in seconds.
    [SerializeField] private float _spawnIntervalMax = 2f;

    // How many of the cats walk in from an edge. 0 is none, 1 is all of them. The rest appear on the map.
    [SerializeField] private float _edgeShare = 0.25f;

    // Layers a cat may not appear on (the buildings).
    [SerializeField] private LayerMask _blockedLayers;

    #endregion

    #region Private Fields

    // The most free cats the pool keeps for later. Far more than will ever be on screen, so no cat is ever thrown away.
    private const int MaxFreeCats = 1000;

    // Seconds until the next spawn attempt.
    private float _countdown;

    // Unity's ready-made pool. ObjectPool<Cat> reads "a pool of Cats".
    private ObjectPool<Cat> _pool;

    // Every cat that is on the map right now.
    // Each cat is handed this list, so it can see who stands near it.
    private List<Cat> _activeCats = new List<Cat>();
    #endregion

    #region Events

    // The shape of a CatRescued listener: no parameters, returns nothing.
    public delegate void CatRescuedEvent();

    // Raised when one of this spawner's cats bursts into hearts. GameSounds listens here.
    // The cats are created while the game runs, so nothing in the scene can be wired to them in the Inspector.
    // The spawner creates them, so it listens to each one and passes the news on.
    public event CatRescuedEvent CatRescued;

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Unity calls Awake when the object loads, before the first frame. It only delegates.
    /// </summary>
    private void Awake()
    {
        CreatePool();
    }

    /// <summary>
    /// Unity calls Update once per frame. It only delegates.
    /// </summary>
    private void Update()
    {
        TickSpawning();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Counts down; at zero, spawns a cat if there is room and restarts the countdown with a random length.
    /// </summary>
    private void TickSpawning()
    {
        _countdown -= Time.deltaTime;

        if (_countdown > 0f)
        {
            return;
        }

        _countdown = Random.Range(_spawnIntervalMin, _spawnIntervalMax);

        // Guard: the screen is full; try again after the next countdown.
        // CountActive is the number of cats that are out of the pool right now.The container's childCount
        // is no use any more: it also counts the switched-off cats that wait in the pool.
        if (_pool.CountActive >= _maxCats)
        {
            return;
        }

        Spawn();
    }

    /// <summary>
    /// Decides where the next cat comes from: an edge, or a free spot somewhere on the map.
    /// </summary>
    private void Spawn()
    {
        // Guard: nothing to draw the cat with.
        if (_coats.Count == 0)
        {
            return;
        }

        // Random.value is a random number from 0 to 1, so this is true for an Edge Share of the cats.
        if (Random.value < _edgeShare)
        {
            SpawnAt(_playArea.RandomEdgePoint(), false);
            return;
        }

        // Try up to 20 random points on the map and take the first one that is not on a building.
        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector3 point = _playArea.RandomPointInside();

            // OverlapPoint returns the collider found at a point on those layers, or null when there is none.
            if (Physics2D.OverlapPoint(point, _blockedLayers) == null)
            {
                SpawnAt(point, true);
                return;
            }
        }

        // Twenty misses in a row: let this one walk in from an edge instead.
        SpawnAt(_playArea.RandomEdgePoint(), false);
    }

    /// <summary>
    /// Takes one cat from the pool, puts it at a point and initializes it.
    /// </summary>
    /// <param name="position">Where the cat appears.</param>
    /// <param name="onTheMap">True for a cat that appears on the map, false for one that walks in from an edge.</param>
    private void SpawnAt(Vector3 position, bool onTheMap)
    {
        // Get hands out a free cat from the pool, or makes a new one when none is free.
        Cat cat = _pool.Get();
        cat.transform.position = position;

        // Random.Range with ints excludes the max, so this always gives a valid index.
        CatCoat coat = _coats[Random.Range(0, _coats.Count)];

        // Initialize gives the cat a fresh start, whether it is brand new or has been on screen ten times before.
        cat.Initialize(_laser, coat, _playArea, _heartBurst, _activeCats);

        // A cat that walks in starts with a run across the map. A cat that is already on the map starts with a rest.
        if (onTheMap)
        {
            cat.SettleIn();
        }
    }

    /// <summary>
    /// Creates the pool and tells it which of our methods does which job.
    /// </summary>
    private void CreatePool()
    {
        // The same four jobs as in HeartPool: make one, switch it on, switch it off, get rid of one.
        // The method names have no brackets after them: we hand over the method itself, we do not call it here.
        _pool = new ObjectPool<Cat>(
            createFunc: CreateCat,
            actionOnGet: OnTakenFromPool,
            actionOnRelease: OnReturnedToPool,
            actionOnDestroy: DestroyCat,
            // In the Editor, report an error if the same cat is put back twice.
            collectionCheck: true,
            // How much room the pool's list starts with. It grows by itself; no cat is created here.
            defaultCapacity: 10,
            maxSize: MaxFreeCats);
    }

    /// <summary>
    /// Called by the pool when a cat is asked for and none is free. Makes one more cat.
    /// </summary>
    /// <returns>The new cat.</returns>
    private Cat CreateCat()
    {
        // Instantiate(prefab, parent): the cat becomes a child of the container.
        Cat cat = Instantiate(_catPrefab, _container);

        // Listen to this cat here, once, where it is made, and not in SpawnAt.
        // SpawnAt runs for every spawn, and one cat object is spawned many times. A "+=" there would add
        // one more listener each time, and one rescue would then be announced two, three, four times.
        cat.Rescued += OnCatRescued;
        cat.Finished += OnCatFinished;

        return cat;
    }

    /// <summary>
    /// Called by the pool every time a cat goes out, new or used. Switches the cat on.
    /// </summary>
    /// <param name="cat">The cat that is going out.</param>
    private void OnTakenFromPool(Cat cat)
    {
        cat.gameObject.SetActive(true);

        // On the map from now on, so the other cats can see it.
        _activeCats.Add(cat);
    }

    /// <summary>
    /// Called by the pool every time a cat comes back. Switches the cat off:
    /// it is no longer drawn and its Update no longer runs, but it still exists.
    /// </summary>
    /// <param name="cat">The cat that came back.</param>
    private void OnReturnedToPool(Cat cat)
    {
        cat.gameObject.SetActive(false);

        // Off the map, so the other cats stop keeping away from it.
        _activeCats.Remove(cat);
    }

    /// <summary>
    /// Called by the pool when a cat comes back and the pool already holds MaxFreeCats free cats.
    /// With the numbers in this game that never happens, but a pool with a size limit needs the method all the same.
    /// </summary>
    /// <param name="cat">The cat the pool has no room for.</param>
    private void DestroyCat(Cat cat)
    {
        Destroy(cat.gameObject);
    }

    /// <summary>
    /// Called by a cat's Finished event. Puts the cat back in the pool.
    /// </summary>
    /// <param name="cat">The cat that is done.</param>
    private void OnCatFinished(Cat cat)
    {
        _pool.Release(cat);
    }

    /// <summary>
    /// Called by a cat's Rescued event. 
    /// Passes the news on to whoever listens to the spawner.
    /// </summary>
    private void OnCatRescued()
    {
        // "?." means "only if someone is listening".
        CatRescued?.Invoke();
    }

    #endregion
}