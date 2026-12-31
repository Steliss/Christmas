using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class CMouseMazeMouse : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField, Min(0f)] private float _followSpeed = 4f;
    [SerializeField, Min(0f)] private float _maxSpeed = 8f;
    [SerializeField, Min(0f)] private float _acceleration = 10f;
    [SerializeField] private bool _canMove = true;

    private float _currentSpeed;
    private Rigidbody2D _rigidbody;
    private Vector2 _targetPos;
    private bool _hasTarget;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        if (_camera == null)
        {
            _camera = Camera.main;
        }

        if (_camera == null)
        {
            Debug.LogError("카메라 확인.", this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        if (MiniGamePause.IsPaused)
            return;

        if (!_canMove || Mouse.current == null)
        {
            _hasTarget = false;
            return;
        }

        Vector3 screenPosition = Mouse.current.position.ReadValue();
        screenPosition.z = 0f;

        _targetPos = _camera.ScreenToWorldPoint(screenPosition);
        _hasTarget = true;
    }

    private void FixedUpdate()
    {
        if (!_canMove || !_hasTarget)
        {
            return;
        }

        MoveMouse();
    }

    private void MoveMouse()
    {
        Vector2 currentPos = _rigidbody.position;
        Vector2 delta = _targetPos - currentPos;

        float distance = delta.magnitude;

        if (distance == 0f)
        {
            _currentSpeed = 0f;
            return;
        }

        // 목표 속도 계산
        float cal = Mathf.Min(distance * _followSpeed, _maxSpeed);

        // 현재 속도를 목표 속도까지 점진적으로 변경
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, cal, _acceleration * Time.fixedDeltaTime);

        // 이동 거리
        cal = Mathf.Min(_currentSpeed * Time.fixedDeltaTime, distance);

        _rigidbody.MovePosition(currentPos + delta * (cal / distance));
    }

    public void SetCanMove(bool canMove)
    {
        _canMove = canMove;
        _hasTarget = false;
    }
}