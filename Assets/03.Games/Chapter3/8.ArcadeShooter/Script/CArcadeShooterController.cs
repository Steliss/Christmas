using UnityEngine;

public class CArcadeShooterController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private CArcadePlayer _player;
    [SerializeField] private CArcadeBoss _boss;
    [SerializeField] private CArcadeProjectile _projectilePrefab;
    [SerializeField] private Transform _projectiles;
    [SerializeField] private Sprite _playerShot;
    [SerializeField] private Sprite _enemyShot;
    [SerializeField] private Sprite _homingShot;
    [SerializeField] private int _poolSize = 40;
    [SerializeField] private Vector2 _bulletBounds = new Vector2(8.7f, 4.18f);
    #endregion

    #region 내부 변수
    private CArcadeProjectile[] _pool;
    private bool _ready;
    #endregion

    #region 프로퍼티
    public Vector2 PlayerPosition => _player.transform.localPosition;
    #endregion

    private void Awake()
    {
        if (_player == null || _boss == null || _projectilePrefab == null || _projectiles == null ||
            _playerShot == null || _enemyShot == null || _homingShot == null || _poolSize < 1 ||
            !_player.HasReferences() || !_boss.HasReferences())
        {
            Debug.LogError("아케이드 슈팅의 필수 참조나 설정을 확인하세요.");
            return;
        }

        _pool = new CArcadeProjectile[_poolSize];
        for (int i = 0; i < _pool.Length; i++)
        {
            _pool[i] = Instantiate(_projectilePrefab, _projectiles);
            _pool[i].gameObject.SetActive(false);
        }
        _ready = true;
    }

    public override void StartGame()
    {
        if (!_ready)
        {
            return;
        }

        StopRound();
        _boss.ResetRound();
        _player.ResetRound();
        _targetValue = _boss.MaxHealth;
        _currentValue = 0f;
        _condition = EGameCondition.Ready;
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || !_player.RegisterInput())
        {
            return;
        }

        _condition = EGameCondition.Playing;
    }

    private void Update()
    {
        if (CPauseMenu.IsPaused)
            return;

        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        float delta = Time.deltaTime;
        _player.Step(this, delta);
        _boss.Step(this, delta);
        Physics2D.SyncTransforms();
        for (int i = 0; i < _pool.Length && _condition == EGameCondition.Playing; i++)
        {
            if (_pool[i].gameObject.activeSelf)
            {
                _pool[i].Step(delta, _bulletBounds, _player.Hitbox, _boss.Hitbox, this);
            }
        }
    }

    public void FirePlayerShot(Vector2 position, float speed, int damage)
    {
        CArcadeProjectile shot = GetFreeProjectile();
        if (shot != null)
        {
            shot.Launch(position, Vector2.up, speed, damage, _playerShot, Color.white);
        }
    }

    public void FireEnemyShot(Vector2 position, Vector2 direction, float speed)
    {
        CArcadeProjectile shot = GetFreeProjectile();
        if (shot != null)
        {
            shot.Launch(position, direction, speed, 0, _enemyShot, Color.white);
        }
    }

    public void FireHomingShot(Vector2 position, float speed, float stopDistance, float duration, float turnSpeed)
    {
        CArcadeProjectile shot = GetFreeProjectile();
        if (shot != null)
        {
            shot.Launch(position, Vector2.down, speed, 0, _homingShot, new Color(0.78f, 0.47f, 1f));
            shot.BeginHoming(stopDistance, duration, turnSpeed);
        }
    }

    private CArcadeProjectile GetFreeProjectile()
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (!_pool[i].gameObject.activeSelf)
            {
                return _pool[i];
            }
        }

        return null;
    }

    public int CountEnemyShots()
    {
        int count = 0;
        for (int i = 0; i < _pool.Length; i++)
        {
            if (_pool[i].gameObject.activeSelf && !_pool[i].IsPlayerShot)
            {
                count++;
            }
        }

        return count;
    }

    public void HitBoss(int damage)
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _boss.TakeDamage(damage);
        _currentValue = _boss.MaxHealth - _boss.Health;
        if (_boss.Health == 0)
        {
            WinGame();
        }
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _boss.gameObject.SetActive(false);
        StopRound();
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing && _condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        StopRound();
        NotifyGameEnd(false);
    }

    private void OnDisable()
    {
        _condition = EGameCondition.None;
        if (_ready)
        {
            StopRound();
        }
    }

    private void StopRound()
    {
        _player.UnregisterInput();
        _boss.StopAttacks();
        for (int i = 0; i < _pool.Length; i++)
        {
            _pool[i].gameObject.SetActive(false);
        }
    }
}
