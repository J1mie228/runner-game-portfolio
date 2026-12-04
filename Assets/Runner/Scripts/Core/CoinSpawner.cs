using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChunkMover _chunkMover;
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private PlayerConfig _playerConfig;

    [Header("Spawn Settings")]
    [SerializeField] private int _poolSize = 20;
    [SerializeField] private float _distanceBetweenSpawns = 15f;
    [SerializeField] private float _spawnDistanceAhead = 100f;
    [SerializeField] private float _despawnDistanceBehind = 20f;

    private List<Coin> _coinPool = new List<Coin>();
    private float _distanceAccumulator;

    private void Awake()
    {
        // Создаем пул монеток
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject coinObj = Instantiate(_coinPrefab, transform);
            Coin coin = coinObj.GetComponent<Coin>();
            coinObj.SetActive(false);
            _coinPool.Add(coin);
        }
    }

    private void Update()
    {
        float speed = _chunkMover.CurrentMoveSpeed;

        // Двигаем активные монетки (точно так же, как препятствия)
        MoveCoins(speed);

        // Копим расстояние для спавна
        _distanceAccumulator += speed * Time.deltaTime;

        if (_distanceAccumulator >= _distanceBetweenSpawns)
        {
            SpawnCoinRow();
            _distanceAccumulator = 0f;
        }
    }

    private void MoveCoins(float speed)
    {
        Vector3 step = Vector3.back * (speed * Time.deltaTime);
        float despawnZ = _playerTransform.position.z - _despawnDistanceBehind;

        foreach (var coin in _coinPool)
        {
            if (!coin.gameObject.activeSelf) continue;

            coin.transform.position += step;

            if (coin.transform.position.z < despawnZ)
                coin.gameObject.SetActive(false);
        }
    }

    private void SpawnCoinRow()
    {
        // Ищем свободную монетку в пуле
        Coin freeCoin = _coinPool.Find(c => !c.gameObject.activeSelf);
        if (freeCoin == null) return;

        // Выбираем случайную полосу
        int laneIndex = Random.Range(0, _playerConfig.LaneXPositions.Length);
        float baseSpawnZ = _playerTransform.position.z + _spawnDistanceAhead;

        // Ставим позицию и включаем
        freeCoin.transform.position = new Vector3(_playerConfig.LaneXPositions[laneIndex], 0.5f, baseSpawnZ);
        freeCoin.gameObject.SetActive(true);
    }
}
