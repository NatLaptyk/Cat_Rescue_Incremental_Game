using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps strays coming: every so often, if fewer than the maximum are on screen, spawns a cat with a random coat.
/// Most cats appear somewhere on the map itself; a few still walk in from an edge.
/// Cats are parented under one container so counting them is just childCount.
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

    // An empty object that spawned cats become children of.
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

    // Seconds until the next spawn attempt.
    private float _countdown;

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
        if (_container.childCount >= _maxCats)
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
    /// Creates one cat at a point, parents it under the container and initializes it.
    /// </summary>
    /// <param name="position">Where the cat appears.</param>
    /// <param name="onTheMap">True for a cat that appears on the map, false for one that walks in from an edge.</param>
    private void SpawnAt(Vector3 position, bool onTheMap)
    {
        // Instantiate(prefab, position, rotation, parent): Quaternion.identity means "no rotation".
        Cat cat = Instantiate(_catPrefab, position, Quaternion.identity, _container);

        // Random.Range with ints excludes the max, so this always gives a valid index.
        CatCoat coat = _coats[Random.Range(0, _coats.Count)];

        cat.Initialize(_laser, coat, _playArea, _heartBurst);

        // Listen to this cat's rescue moment. No "-=" is needed later: a cat's list of listeners is destroyed together with the cat.
        cat.Rescued += OnCatRescued;

        // A cat that walks in starts with a run across the map. A cat that is already on the map starts with a rest.
        if (onTheMap)
        {
            cat.SettleIn();
        }
    }

    /// <summary>
    /// Called by a cat's Rescued event. Passes the news on to whoever listens to the spawner.
    /// </summary>
    private void OnCatRescued()
    {
        // "?." means "only if someone is listening".
        CatRescued?.Invoke();
    }

    #endregion
}