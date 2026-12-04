using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int _coinValue = 1;
    [SerializeField] private float _coinFlipSpeed = 200f;

    public int Value => _coinValue;
    public static event Action<int> OnCoinCollected;

    void Update()
    {
        transform.Rotate(Vector3.forward * _coinFlipSpeed * Time.deltaTime);
    }

    public void Collect()
    {
        // 1. Вызываем событие для CoinManager
        OnCoinCollected?.Invoke(_coinValue);
        
        // 2. Выключаем объект
        gameObject.SetActive(false);
    }
}
