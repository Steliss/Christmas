using System.Collections.Generic;
using UnityEngine;


public class CPlayerMovement56 : MonoBehaviour
{
    public event System.Action OnDogMet;

    [SerializeField] private CInputCommandHub _commandHub;
    [SerializeField, Min(0f)] private float _moveSpeed = 4f;
    [SerializeField] private LayerMask _wallMask;
    [SerializeField, Min(0.01f)] private float _bodySize = 0.7f;

    private readonly List<Vector2> _held = new(4);
    private readonly List<(EKeyAction key, IInputCommand down, IInputCommand up)> _commands = new(4);
    private Animator _animator;
    private SpriteRenderer _sprite;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _sprite = GetComponent<SpriteRenderer>();
        if (!_commandHub)
            _commandHub = FindFirstObjectByType<CInputCommandHub>();
        if (_wallMask.value == 0)
            _wallMask = LayerMask.GetMask("Wall");

        Bind(EKeyAction.W, Vector2.up);
        Bind(EKeyAction.S, Vector2.down);
        Bind(EKeyAction.D, Vector2.right);
        Bind(EKeyAction.A, Vector2.left);
    }

    private void Bind(EKeyAction key, Vector2 direction)
    {
        _commands.Add((key, new CActionCommand(() =>
        {
            _held.Remove(direction);
            _held.Add(direction);
        }), new CActionCommand(() => _held.Remove(direction))));
    }

    private void OnEnable()
    {
        _animator.speed = 0f;
        if (!_commandHub)
        {
            Debug.LogError("[CPlayerMovement56] CommandHub를 찾을 수 없습니다.", this);
            enabled = false;
            return;
        }

        foreach (var command in _commands)
        {
            _commandHub.RegisterDown(command.key, command.down);
            _commandHub.RegisterUp(command.key, command.up);
        }
    }

    private void Update()
    {
        if (_held.Count == 0)
        {
            _animator.speed = 0f;
            return;
        }

        // 마지막으로 누른 방향을 우선하고, 키를 떼면 이전 방향으로 돌아간다.
        Vector2 direction = _held[^1];
        float distance = _moveSpeed * Time.deltaTime;
        const float skin = 0.03f;
        var hit = Physics2D.BoxCast(transform.position, Vector2.one * _bodySize, 0f,
            direction, distance + skin, _wallMask);
        if (hit)
            distance = Mathf.Clamp(hit.distance - skin, 0f, distance);

        Vector3 previous = transform.position;
        transform.position = previous + (Vector3)(direction * distance);
        _sprite.flipX = direction.x < 0f;
        _animator.SetBool("Horizontal", direction.x != 0f);
        _animator.SetBool("Down", direction.y < 0f);
        _animator.speed = transform.position == previous ? 0f : 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isActiveAndEnabled && other.CompareTag("Enemy"))
            OnDogMet?.Invoke();
    }

    private void OnDisable()
    {
        _held.Clear();
        _animator.speed = 0f;
        if (!_commandHub)
            return;

        foreach (var command in _commands)
        {
            _commandHub.UnregisterDown(command.key, command.down);
            _commandHub.UnregisterUp(command.key, command.up);
        }
    }
}
