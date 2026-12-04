using System;
using UnityEngine;

public class PlayerObstacleDetector : MonoBehaviour
{
    [SerializeField] private float _rayCastDistance = 1.5f;
    [SerializeField] private LayerMask _obstacleLayer;

    private CharacterController _controller;

    public static event Action OnPlayerHitObstacle;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float yOffset = (_controller.height / 2) - 1.5f; 

        Vector3 origin = transform.position + Vector3.up * yOffset;

        float sphereRadius = _controller.radius * 0.09f;

        Debug.DrawLine(origin, origin + Vector3.forward * _rayCastDistance, Color.red);
    
        Debug.DrawRay(origin, Vector3.forward * _rayCastDistance, Color.green);

        if(Physics.SphereCast(origin, sphereRadius, Vector3.forward, out RaycastHit hit, _rayCastDistance, _obstacleLayer))
        {
            if (hit.collider.CompareTag("Obstacle"))
            {
                OnPlayerHitObstacle?.Invoke();
            }
        }
    }
}
