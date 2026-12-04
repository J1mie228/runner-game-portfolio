using System;
using UnityEngine;

public class PlayerCoinCollector : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _collectRadius = 0.8f; // Радиус сбора вокруг игрока
    [SerializeField] private LayerMask _coinLayer;

    public static event Action<int> OnPlayerHitCoin; // Передаем ценность монетки (Value)

    private void Update()
    {
        // Центр сферы сбора (чуть выше ног)
        Vector3 center = transform.position + Vector3.up * 0.5f;

        // Ищем все коллайдеры в радиусе
        Collider[] hitColliders = Physics.OverlapSphere(center, _collectRadius, _coinLayer);

        foreach (var hit in hitColliders)
        {
            // Пытаемся получить компонент Coin
            if (hit.TryGetComponent(out Coin coin))
            {
                // Вызываем событие с ценностью монетки и уничтожаем/деактивируем её
                OnPlayerHitCoin?.Invoke(coin.Value); // Предполагаем, что у Coin есть поле Value
                
                // ОБЯЗАТЕЛЬНО: убираем монетку из мира, иначе она соберется 60 раз в секунду
                coin.Collect(); 
                
                Debug.Log("+");
            }
        }
    }
}
