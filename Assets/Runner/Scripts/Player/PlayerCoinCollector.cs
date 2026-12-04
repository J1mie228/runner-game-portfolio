using System;
using UnityEngine;

public class PlayerCoinCollector : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _collectRadius = 0.8f;
    [SerializeField] private LayerMask _coinLayer;

    private void Update()
    {
        Vector3 center = transform.position + Vector3.up * 0.5f;
        Collider[] hitColliders = Physics.OverlapSphere(center, _collectRadius, _coinLayer);

        foreach (var hit in hitColliders)
        {
            // Проверка: если объект уже выключен (например, собран другой монеткой), пропускаем
            if (!hit.gameObject.activeInHierarchy) continue;

            if (hit.TryGetComponent(out Coin coin))
            {
                coin.Collect(); // Вся логика (событие + выключение) внутри Coin
                Debug.Log("+");
            }
        }
    }
}
