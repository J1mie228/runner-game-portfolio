using System;
using UnityEngine;

public class ScoreByDistance : MonoBehaviour
{
    [SerializeField] private ChunkMover _chunkMover;
    [SerializeField] private float _scorePerMeter = 1f;

    private int _totalScore;

    private int _recordScore;
    private float _accumulatedDistance;

    public int TotalScore => _totalScore;

    public int RecordScore => _recordScore;

    public static event Action<int, int> OnScoreChanged;

    void Awake()
    {
        _recordScore = PlayerPrefs.GetInt("Record", 0);
    }

    private void Update()
    {
        if (_chunkMover == null) return;

        float distanceThisFrame = _chunkMover.CurrentMoveSpeed * Time.deltaTime;
        
        _accumulatedDistance += distanceThisFrame;

        if (_accumulatedDistance >= 1f)
        {
            int metersToAdd = Mathf.FloorToInt(_accumulatedDistance);
            
            _accumulatedDistance -= metersToAdd;

            AddScore(Mathf.RoundToInt(metersToAdd * _scorePerMeter));
        }
    }

    public void AddScore(int amount)
    {
        if (amount <= 0) return;

        _totalScore += amount;

        if(_totalScore > _recordScore)
            _recordScore = _totalScore;
         
        OnScoreChanged?.Invoke(_totalScore, _recordScore);
        SaveManager.Instance.SaveRecord(_totalScore, _recordScore);
    }
}
