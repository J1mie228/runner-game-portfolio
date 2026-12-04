using System;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private int _totalCoins;
    public static event Action<int> OnCoinsChanged;

    public int TotalCoins => _totalCoins;

    private void OnEnable()
    {
        Coin.OnCoinCollected += AddCoin;
    }

    private void OnDisable()
    {
        Coin.OnCoinCollected -= AddCoin;
    }

    void Awake()
    {
        _totalCoins = PlayerPrefs.GetInt("Coins", 0);
    }

    private void AddCoin(int amount)
    {
        _totalCoins += amount;
        OnCoinsChanged?.Invoke(_totalCoins);
    }
}
