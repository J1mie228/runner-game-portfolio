using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance {get; private set;}

    [SerializeField] private CoinManager _coinManager;
    [SerializeField] private ScoreByDistance _scoreManager;

    void OnEnable()
    {
        CoinManager.OnCoinsChanged += SaveCoins;
        ScoreByDistance.OnScoreChanged += SaveRecord;
    }

    void OnDisable()
    {
        CoinManager.OnCoinsChanged -= SaveCoins;
        ScoreByDistance.OnScoreChanged -= SaveRecord;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveCoins(int amount)
    {
        PlayerPrefs.SetInt("Coins", amount);
        PlayerPrefs.Save();
    }

    public void SaveRecord(int score, int record)
    {
        PlayerPrefs.SetInt("Record", record);
        PlayerPrefs.Save();
    }
}
