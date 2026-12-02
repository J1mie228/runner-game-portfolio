using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChunkMover _chunkMover;
    [SerializeField] private Transform _playerTransform;

    [Header("Prefabs & Lanes")]
    [SerializeField] private GameObject[] _obstaclePrefabs;
    [SerializeField] private float[] _laneXPositions = { -3f, 0f, 3f };

    [Header("Pool")]
    [SerializeField] private int _poolSize = 10;

    [Header("Spawn (по расстоянию)")]
    [SerializeField] private float _distanceBetweenSpawns = 20f;
    [SerializeField] private float _spawnDistanceAhead = 100f;
    [SerializeField] private float _despawnDistanceBehind = 20f;

    private List<GameObject> _obstaclePool = new List<GameObject>();
    private float _distanceAccumulator;

    private void Awake()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject prefab = _obstaclePrefabs[Random.Range(0, _obstaclePrefabs.Length)];
            GameObject obstacle = Instantiate(prefab, transform);
            obstacle.SetActive(false);
            _obstaclePool.Add(obstacle);
        }
    }

    private void Update()
    {
        float speed = _chunkMover.CurrentMoveSpeed;

        MoveObstacles(speed);

        _distanceAccumulator += speed * Time.deltaTime;

        if (_distanceAccumulator >= _distanceBetweenSpawns)
        {
            SpawnRow();
            _distanceAccumulator = 0f;
        }
    }

    private void MoveObstacles(float speed)
    {
        Vector3 step = Vector3.back * (speed * Time.deltaTime);
        float despawnZ = _playerTransform.position.z - _despawnDistanceBehind;

        foreach (var obstacle in _obstaclePool)
        {
            if (!obstacle.activeSelf) continue;

            obstacle.transform.position += step;

            if (obstacle.transform.position.z < despawnZ)
                obstacle.SetActive(false);
        }
    }

    private void SpawnRow()
    {
        GameObject first = _obstaclePool.FirstOrDefault(o => !o.activeSelf);
        if (first == null) return;

        int lanes = Random.Range(1, _laneXPositions.Length);
    
        var laneIndices = Enumerable.Range(0, _laneXPositions.Length)
                                .OrderBy(_ => Random.value)
                                .ToList();

        float baseSpawnZ = _playerTransform.position.z + _spawnDistanceAhead;

        int lane1 = laneIndices[0];
        first.transform.position = new Vector3(_laneXPositions[lane1], 0f, baseSpawnZ);
        first.SetActive(true);

        if (lanes > 1)
        {
            GameObject second = _obstaclePool.FirstOrDefault(o => !o.activeSelf && o != first);
            if (second != null)
            {
                int lane2 = laneIndices[1];
            
                float zOffset = Random.Range(3f, 6f) * (Random.value > 0.5f ? 1f : -1f);
            
                second.transform.position = new Vector3(_laneXPositions[lane2], 0f, baseSpawnZ + zOffset);
                second.SetActive(true);
            }
        }
    }
}
