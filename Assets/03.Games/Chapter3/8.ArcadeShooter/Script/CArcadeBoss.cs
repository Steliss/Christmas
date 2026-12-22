using UnityEngine;

public class CArcadeBoss : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private Collider2D _hitbox;
    [SerializeField] private Transform _healthFill;
    [SerializeField] private int _maxHealth = 30;
    [SerializeField] private float[] _positions = { -4.75f, 0f, 4.75f };
    [SerializeField] private float _moveTime = 0.7f;
    [SerializeField] private float _firstAttackDelay = 0.8f;
    [SerializeField] private float _attackDelay = 1.22f;
    [SerializeField] private int _enemyShotLimit = 14;
    [SerializeField] private float _muzzleOffset = 0.8f;
    [SerializeField] private int _straightCount = 3;
    [SerializeField] private int _straightBursts = 2;
    [SerializeField] private float _straightInterval = 0.35f;
    [SerializeField] private float _straightSpacing = 2.15f;
    [SerializeField] private float _straightSpeed = 4.5f;
    [SerializeField] private int _homingCount = 1;
    [SerializeField] private float _homingSpeed = 4f;
    [SerializeField] private float _homingStopDistance = 2.25f;
    [SerializeField] private float _homingDuration = 0.8f;
    [SerializeField] private float _homingTurnSpeed = 105f;
    [SerializeField] private int _fanCount = 5;
    [SerializeField] private float _fanAngle = 120f;
    [SerializeField] private float _fanSpeed = 3.5f;
    #endregion

    #region 내부 변수
    private int _health;
    private float _delay;
    private int _positionIndex;
    private int _attacksBeforeMove;
    private int _burstsRemaining;
    private bool _moving;
    private float _moveStart;
    private float _moveElapsed;
    #endregion

    #region 프로퍼티
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public Collider2D Hitbox => _hitbox;
    #endregion

    public bool HasReferences()
    {
        return _hitbox != null && _healthFill != null && _maxHealth > 0 &&
               _positions != null && _positions.Length == 3 && _moveTime > 0f &&
               _straightCount > 0 && _straightBursts > 0 && _straightInterval > 0f &&
               _straightSpeed > 0f && _homingCount > 0 && _homingSpeed > 0f &&
               _fanCount > 0 && _fanSpeed > 0f;
    }

    public void ResetRound()
    {
        StopAttacks();
        _positionIndex = 1;
        SetPosition(_positions[_positionIndex]);
        _health = _maxHealth;
        UpdateHealthBar();
        _attacksBeforeMove = Random.Range(1, 3);
        _delay = _firstAttackDelay;
        gameObject.SetActive(true);
    }

    public void StopAttacks()
    {
        _moving = false;
        _moveElapsed = 0f;
        _attacksBeforeMove = 0;
        _burstsRemaining = 0;
        _delay = 0f;
    }

    public void TakeDamage(int damage)
    {
        _health = Mathf.Max(0, _health - damage);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        _healthFill.localScale = new Vector3((float)_health / _maxHealth, 1f, 1f);
    }

    public void Step(CArcadeShooterController game, float delta)
    {
        if (_moving)
        {
            _moveElapsed += delta;
            SetPosition(Mathf.SmoothStep(_moveStart, _positions[_positionIndex], _moveElapsed / _moveTime));
            if (_moveElapsed >= _moveTime)
            {
                _moving = false;
                _delay = 0.25f;
            }

            return;
        }

        _delay -= delta;
        if (_delay > 0f)
        {
            return;
        }

        if (_burstsRemaining > 0)
        {
            FireStraight(game);
            return;
        }

        if (_attacksBeforeMove == 0)
        {
            BeginMove();
            return;
        }

        if (game.CountEnemyShots() >= _enemyShotLimit)
        {
            return;
        }

        _attacksBeforeMove--;
        int pattern = Random.Range(0, 3);
        Vector2 muzzle = (Vector2)transform.localPosition + Vector2.down * _muzzleOffset;
        if (pattern == 0)
        {
            _burstsRemaining = _straightBursts;
            FireStraight(game);
        }
        else if (pattern == 1)
        {
            for (int i = 0; i < _homingCount; i++)
            {
                float offset = (i - (_homingCount - 1) * 0.5f) * _straightSpacing;
                game.FireHomingShot(muzzle + Vector2.right * offset, _homingSpeed, _homingStopDistance,
                    _homingDuration, _homingTurnSpeed);
            }
            _delay = _attackDelay;
        }
        else
        {
            FireFan(game, muzzle);
            _delay = _attackDelay;
        }
    }

    private void FireStraight(CArcadeShooterController game)
    {
        Vector2 muzzle = (Vector2)transform.localPosition + Vector2.down * _muzzleOffset;
        for (int i = 0; i < _straightCount; i++)
        {
            float offset = (i - (_straightCount - 1) * 0.5f) * _straightSpacing;
            game.FireEnemyShot(muzzle + Vector2.right * offset, Vector2.down, _straightSpeed);
        }

        _burstsRemaining--;
        _delay = _attackDelay;
        if (_burstsRemaining > 0)
        {
            _delay = _straightInterval;
        }
    }

    private void FireFan(CArcadeShooterController game, Vector2 muzzle)
    {
        for (int i = 0; i < _fanCount; i++)
        {
            float angle = 0f;
            if (_fanCount > 1)
            {
                angle = -_fanAngle * 0.5f + _fanAngle * i / (_fanCount - 1);
            }

            float radians = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians));
            game.FireEnemyShot(muzzle, direction, _fanSpeed);
        }
    }

    private void BeginMove()
    {
        _positionIndex = (_positionIndex + Random.Range(1, 3)) % _positions.Length;
        _moveStart = transform.localPosition.x;
        _moveElapsed = 0f;
        _moving = true;
        _attacksBeforeMove = Random.Range(1, 3);
    }

    private void SetPosition(float x)
    {
        Vector3 position = transform.localPosition;
        position.x = x;
        transform.localPosition = position;
    }
}
