using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps strays coming: every one to two seconds, if fewer than the maximum are on screen,
/// spawns a cat with a random coat just outside the play area and hands it what it needs.
/// Cats are parented under one container so counting them is just childCount.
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

    // An empty object that spawned cats become children of.
    [SerializeField] private Transform _container;

    // Never more than this many cats at once.
    [SerializeField] private int _maxCats = 6;

    // Shortest wait between spawns, in seconds.
    [SerializeField] private float _spawnIntervalMin = 1f;

    // Longest wait between spawns, in seconds.
    [SerializeField] private float _spawnIntervalMax = 2f;

    #endregion

    #region Private Fields

    // Seconds until the next spawn attempt.
    private float _countdown;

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
    /// Creates one cat at an edge point, parents it under the container, and initializes it.
    /// </summary>
    private void Spawn()
    {
        // Guard: nothing to draw the cat with.
        if (_coats.Count == 0)
        {
            return;
        }

        Vector3 position = _playArea.RandomEdgePoint();

        // Instantiate(prefab, position, rotation, parent): Quaternion.identity means "no rotation".
        Cat cat = Instantiate(_catPrefab, position, Quaternion.identity, _container);

        // Random.Range with ints excludes the max, so this always gives a valid index.
        CatCoat coat = _coats[Random.Range(0, _coats.Count)];

        cat.Initialize(_laser, coat, _playArea);
    }

    #endregion
}
