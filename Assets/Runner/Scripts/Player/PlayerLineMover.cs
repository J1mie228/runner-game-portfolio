using UnityEngine;

public class PlayerLineMover : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private float _baseAnimSpeed = 1f;
    [SerializeField] private float _maxAnimSpeed = 2f;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Transform _characterModelTransform;
    [SerializeField] private PlayerConfig _playerConfig;

    private float _speedTimer;

    private float _elapsedTime;

    private float _animSpeed;

    private int _currentLaneIndex = 1;

    private float _verticalVelocity;

    private void OnEnable()
    {
        PlayerSwipeInput.OnHorizontalSwipe += HandleHorizontalSwipe;
        PlayerSwipeInput.OnSwipeUp += TryJump;
    }

    private void OnDisable()
    {
        PlayerSwipeInput.OnHorizontalSwipe -= HandleHorizontalSwipe;
        PlayerSwipeInput.OnSwipeUp -= TryJump;
    }

    void Awake()
    {
        _elapsedTime = 0f;
        _animSpeed = 1f;
    }

    private void Update()
    {
        ApplyGravity();
        Move();
        UpdateAnimSpeed();
    }

    private void Move()
    {
        float horizontalMove = CalculateHorizontalMove();

        Vector3 move = new Vector3(horizontalMove, _verticalVelocity * Time.deltaTime, 0f);

        _characterController.Move(move);
        _animator.SetBool("IsGrounded", _characterController.isGrounded);
    }

    private void ApplyGravity()
    {
        if (_characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        _verticalVelocity += _playerConfig.Gravity * Time.deltaTime;
    }

    private void TryJump()
    {
        if (!_characterController.isGrounded)
            return;

        _verticalVelocity = Mathf.Sqrt(_playerConfig.JumpHeight * -2f * _playerConfig.Gravity);
        _animator.SetTrigger("Jump");
    }

    private float CalculateHorizontalMove()
    {
        float currentX = transform.position.x;
        float targetX = _playerConfig.LaneXPositions[_currentLaneIndex];

        float nextX = Mathf.MoveTowards(currentX, targetX, _playerConfig.LaneChangeSpeed * Time.deltaTime);

        return nextX - currentX;
    }

    private void HandleHorizontalSwipe(SwipeDirection direction)
    {
        _currentLaneIndex += direction.ToLaneDelta();

        _currentLaneIndex = Mathf.Clamp(_currentLaneIndex, 0, _playerConfig.LaneXPositions.Length - 1);
    }

    private void UpdateAnimSpeed()
    {
        _speedTimer += Time.deltaTime;

        if (_speedTimer >= 10f)
        {
            _speedTimer -= 10f;

            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("RemRun"))
                _animSpeed = Mathf.Min(_animSpeed + 0.1f, 2f);
        }

        bool isRunning = _animator.GetCurrentAnimatorStateInfo(0).IsName("RemRun");
        _animator.speed = isRunning ? _animSpeed : 1f;
    }
}
