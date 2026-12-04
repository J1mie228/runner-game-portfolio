using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CoinManager _coinManager;
    private bool _isGameOver;

    private void OnEnable()
    {
        PlayerObstacleDetector.OnPlayerHitObstacle += HandlePlayerHit;
    }

    private void OnDisable()
    {
        PlayerObstacleDetector.OnPlayerHitObstacle -= HandlePlayerHit;
    }

    private void HandlePlayerHit()
    {
        if (_isGameOver)
            return;

        _isGameOver = true;
        Debug.Log("Game Over");

        SaveManager.Instance.SaveCoins(_coinManager.TotalCoins);

        Time.timeScale = 0f;
    }
}
