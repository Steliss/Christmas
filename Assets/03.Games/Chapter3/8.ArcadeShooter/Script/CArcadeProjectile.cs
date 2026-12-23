using UnityEngine;

public class CArcadeProjectile : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private float _hitRadius = 0.085f;
    #endregion

    #region 내부 변수
    private Vector2 _direction;
    private float _speed;
    private int _damage;
    private bool _homing;
    private float _stopDistance;
    private float _homingTime;
    private float _turnSpeed;
    #endregion

    #region 프로퍼티
    public bool IsPlayerShot => _damage > 0;
    #endregion

    public void Launch(Vector2 position, Vector2 direction, float speed, int damage, Sprite sprite, Color color)
    {
        transform.localPosition = position;
        transform.localRotation = Quaternion.identity;
        _direction = direction;
        _speed = speed;
        _damage = damage;
        transform.localScale = Vector3.one;
        if (!IsPlayerShot)
        {
            transform.localScale *= 0.9f;
        }
        _homing = false;
        _sprite.sprite = sprite;
        _sprite.color = color;
        gameObject.SetActive(true);
    }

    public void BeginHoming(float stopDistance, float duration, float turnSpeed)
    {
        _homing = true;
        _stopDistance = stopDistance;
        _homingTime = duration;
        _turnSpeed = turnSpeed;
    }

    public void Step(float delta, Vector2 bounds, Collider2D player, Collider2D boss, CArcadeShooterController game)
    {
        Vector2 position = transform.localPosition;
        if (_homing)
        {
            Steer(game.PlayerPosition - position, delta);
        }

        Vector2 next = position + _direction * (_speed * delta);
        Collider2D target = player;
        if (IsPlayerShot)
        {
            target = boss;
        }

        Vector2 worldStart = transform.position;
        Vector2 worldEnd = transform.parent.TransformPoint(next);
        if (HitsTarget(target, worldStart, worldEnd))
        {
            gameObject.SetActive(false);
            if (IsPlayerShot)
            {
                game.HitBoss(_damage);
            }
            else
            {
                game.LossGame();
            }
            return;
        }

        transform.localPosition = next;
        if (Mathf.Abs(next.x) > bounds.x || Mathf.Abs(next.y) > bounds.y)
        {
            gameObject.SetActive(false);
        }
    }

    private void Steer(Vector2 offset, float delta)
    {
        _homingTime -= delta;
        if (_homingTime <= 0f || offset.magnitude <= _stopDistance)
        {
            _homing = false;
            _sprite.color = new Color(1f, 0.52f, 0.14f);
            return;
        }

        float currentAngle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        float targetAngle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
        float angle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, _turnSpeed * delta);
        float radians = angle * Mathf.Deg2Rad;
        _direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        transform.localRotation = Quaternion.Euler(0f, 0f, angle + 90f);
        float flash = 0.69f + Mathf.PingPong(_homingTime * 3f, 0.31f);
        _sprite.color = new Color(0.78f * flash, 0.47f * flash, flash);
    }

    private bool HitsTarget(Collider2D target, Vector2 start, Vector2 end)
    {
        float hitRadius = _hitRadius * transform.localScale.x;
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(start, end) / hitRadius));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = Vector2.Lerp(start, end, (float)i / steps);
            if ((target.ClosestPoint(point) - point).sqrMagnitude <= hitRadius * hitRadius)
            {
                return true;
            }
        }

        return false;
    }
}
