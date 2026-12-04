using System;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private int _totalCoins;
    public static event Action<int> OnCoinsChanged;

    private void OnEnable()
    {
        Coin.OnCoinCollected += AddCoin;
    }

    private void OnDisable()
    {
        Coin.OnCoinCollected -= AddCoin;
    }

    private void AddCoin(int amount)
    {
        _totalCoins += amount;
        OnCoinsChanged?.Invoke(_totalCoins);
    }
}
