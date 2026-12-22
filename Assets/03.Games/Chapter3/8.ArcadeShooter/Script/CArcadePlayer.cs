using UnityEngine;
using UnityEngine.InputSystem;

public class CArcadePlayer : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private Collider2D _hitbox;
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private float _moveLimit = 7.55f;
    [SerializeField] private float _startY = -2.96f;
    [SerializeField] private float _fireInterval = 0.2f;
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _shotSpeed = 15f;
    [SerializeField] private float _muzzleOffset = 0.42f;
    #endregion

    #region 내부 변수
    private EKeyAction[] _keys = { EKeyAction.A, EKeyAction.D, EKeyAction.Space };
    private CInputCommandHub _hub;
    private IInputCommand[] _down;
    private IInputCommand[] _up;
    private bool _left;
    private bool _right;
    private bool _fire;
    private float _fireTime;
    #endregion

    #region 프로퍼티
    public Collider2D Hitbox => _hitbox;
    #endregion

    private void Awake()
    {
        _down = new IInputCommand[]
        {
            new CActionCommand(() => _left = true),
            new CActionCommand(() => _right = true),
            new CActionCommand(() => _fire = true)
        };
        _up = new IInputCommand[]
        {
            new CActionCommand(() => _left = false),
            new CActionCommand(() => _right = false),
            new CActionCommand(() => _fire = false)
        };
    }

    public bool HasReferences()
    {
        return _hitbox != null && _moveSpeed > 0f && _moveLimit > 0f &&
               _fireInterval > 0f && _damage > 0 && _shotSpeed > 0f;
    }

    public void ResetRound()
    {
        transform.localPosition = new Vector3(0f, _startY, 0f);
        _fireTime = 0f;
    }

    public bool RegisterInput()
    {
        _hub = FindFirstObjectByType<CInputCommandHub>();
        if (_hub == null || !_hub.isActiveAndEnabled)
        {
            _hub = null;
            Debug.LogError("아케이드 슈팅의 입력 커맨드 허브가 준비되지 않았습니다.");
            return false;
        }

        for (int i = 0; i < _keys.Length; i++)
        {
            _hub.RegisterDown(_keys[i], _down[i]);
            _hub.RegisterUp(_keys[i], _up[i]);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            _left = keyboard.aKey.isPressed;
            _right = keyboard.dKey.isPressed;
            _fire = keyboard.spaceKey.isPressed;
        }

        return true;
    }

    public void UnregisterInput()
    {
        if (_hub != null)
        {
            for (int i = 0; i < _keys.Length; i++)
            {
                _hub.UnregisterDown(_keys[i], _down[i]);
                _hub.UnregisterUp(_keys[i], _up[i]);
            }
        }

        _hub = null;
        _left = false;
        _right = false;
        _fire = false;
        _fireTime = 0f;
    }

    public void Step(CArcadeShooterController game, float delta)
    {
        Vector3 position = transform.localPosition;
        if (_left && !_right)
        {
            position.x -= _moveSpeed * delta;
        }
        else if (_right && !_left)
        {
            position.x += _moveSpeed * delta;
        }

        position.x = Mathf.Clamp(position.x, -_moveLimit, _moveLimit);
        transform.localPosition = position;
        _fireTime -= delta;
        if (_fireTime > 0f)
        {
            return;
        }

        if (!_fire)
        {
            _fireTime = 0f;
            return;
        }

        game.FirePlayerShot((Vector2)position + Vector2.up * _muzzleOffset, _shotSpeed, _damage);
        _fireTime = Mathf.Max(0f, _fireTime + _fireInterval);
    }
}
