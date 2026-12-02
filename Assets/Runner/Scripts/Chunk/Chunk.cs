using System;
using System.IO;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private float _chunkLength = 30f;
    [SerializeField] private ChunkDecor _decorRandomizer;

    public static event Action<Chunk> OnChunkSpawned;

    public float Length => _chunkLength;

    void Awake()
    {
        OnChunkSpawned?.Invoke(this);
    }

    public void OnRecycled()
    {
        _decorRandomizer?.Randomize();
    }

    private void OnValidate()
    {
        _chunkLength = Mathf.Max(1f, _chunkLength);
    }
}
