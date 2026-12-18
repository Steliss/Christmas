using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class CDogRandomWalk56 : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _moveSpeed = 3f;
    [SerializeField] private LayerMask _wallMask;
    [SerializeField, Min(0.01f)] private float _wallClearance = 0.76f;
    [SerializeField, Min(0f)] private float _wallCheckDistance = 0.12f;

    private static readonly Vector2[] Directions =
        { Vector2.up, Vector2.down, Vector2.right, Vector2.left };

    private readonly Vector2[] _openDirections = new Vector2[4];
    private Animator _animator;
    private SpriteRenderer _sprite;
    private Vector2 _direction;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _sprite = GetComponent<SpriteRenderer>();

        if (_wallMask.value == 0)
            _wallMask = LayerMask.GetMask("Wall");
    }

    private void OnEnable()
    {
        _direction = Vector2.zero;
    }

    private RaycastHit2D CheckWall(Vector2 direction, float distance)
    {
        return Physics2D.BoxCast(transform.position, Vector2.one * _wallClearance,
            0f, direction, distance, _wallMask);
    }

    private void ChooseDirection()
    {
        int count = 0;
        foreach (Vector2 direction in Directions)
        {
            // 경계에서 부동소수점 오차로 방금 막힌 방향을 다시 고르지 않도록 한다.
            if (!CheckWall(direction, _wallCheckDistance + 0.001f))
                _openDirections[count++] = direction;
        }

        if (count == 0)
        {
            _direction = Vector2.zero;
            return;
        }

        _direction = _openDirections[Random.Range(0, count)];
        _sprite.flipX = _direction.x < 0f;
        _sprite.flipY = _direction.y < 0f;
        _animator.SetBool("Horizontal", _direction.x != 0f);
    }

    private void Update()
    {
        float step = _moveSpeed * Time.deltaTime;
        if (step <= 0f)
            return;

        if (_direction == Vector2.zero)
        {
            ChooseDirection();
            if (_direction == Vector2.zero)
                return;
        }

        // 이번 프레임의 이동 거리까지 검사해 빠르게 움직여도 벽을 통과하지 않는다.
        RaycastHit2D hit = CheckWall(_direction, step + _wallCheckDistance);
        if (hit)
            step = Mathf.Clamp(hit.distance - _wallCheckDistance, 0f, step);

        transform.position += (Vector3)(_direction * step);

        if (hit)
            ChooseDirection();
    }
}
