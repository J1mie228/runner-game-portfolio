using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _recordText;

    [SerializeField] private string _scoreLabel = "Score: ";
    [SerializeField] private string _recordLabel = "Record: ";

    void OnEnable()
    {
        CoinManager.OnCoinsChanged += UpdateCoinsText;
        ScoreByDistance.OnScoreChanged += UpdateScoreText;
    }

    void OnDisable()
    {
        Coin.OnCoinCollected -= UpdateCoinsText;
        ScoreByDistance.OnScoreChanged -= UpdateScoreText;
    }

    void Awake()
    {
        _coinsText.text = PlayerPrefs.GetInt("Coins", 0).ToString();
    }

    private void UpdateCoinsText(int amount)
    {
        _coinsText.text = amount.ToString();
    }

    private void UpdateScoreText(int score, int record)
    {
        _scoreText.text = _scoreLabel + score.ToString();
        _recordText.text = _recordLabel + record.ToString();
    }


}
