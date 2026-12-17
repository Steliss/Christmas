using UnityEngine;

public class CMaidMovement : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private CInputCommandHub _commandHub;
    [SerializeField, Min(0f)] private float _moveSpeed = 4f;
    #endregion

    #region 내부 변수
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private bool _isUpPressed;
    private bool _isDownPressed;
    private bool _isLeftPressed;
    private bool _isRightPressed;

    private IInputCommand _upDownCommand;
    private IInputCommand _upUpCommand;

    private IInputCommand _downDownCommand;
    private IInputCommand _downUpCommand;

    private IInputCommand _leftDownCommand;
    private IInputCommand _leftUpCommand;

    private IInputCommand _rightDownCommand;
    private IInputCommand _rightUpCommand;
    #endregion

    private void Awake()
    {
        if (_commandHub == null)
        {
            _commandHub = FindFirstObjectByType<CInputCommandHub>();
        }

        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _upDownCommand = new CActionCommand(() => _isUpPressed = true);
        _upUpCommand = new CActionCommand(() => _isUpPressed = false);

        _downDownCommand = new CActionCommand(() => _isDownPressed = true);
        _downUpCommand = new CActionCommand(() => _isDownPressed = false);

        _leftDownCommand = new CActionCommand(() => _isLeftPressed = true);
        _leftUpCommand = new CActionCommand(() => _isLeftPressed = false);

        _rightDownCommand = new CActionCommand(() => _isRightPressed = true);
        _rightUpCommand = new CActionCommand(() => _isRightPressed = false);
    }

    private void OnEnable()
    {
        if (_commandHub == null)
        {
            Debug.LogError("[CMaidMovement] InputHub가 연결되지 않음", this);
            enabled = false;
            return;
        }

        _commandHub.RegisterDown(EKeyAction.W, _upDownCommand);
        _commandHub.RegisterUp(EKeyAction.W, _upUpCommand);

        _commandHub.RegisterDown(EKeyAction.S, _downDownCommand);
        _commandHub.RegisterUp(EKeyAction.S, _downUpCommand);

        _commandHub.RegisterDown(EKeyAction.A, _leftDownCommand);
        _commandHub.RegisterUp(EKeyAction.A, _leftUpCommand);

        _commandHub.RegisterDown(EKeyAction.D, _rightDownCommand);
        _commandHub.RegisterUp(EKeyAction.D, _rightUpCommand);
    }

    private void Update()
    {
        Vector3 direction = Vector3.zero;

        if (_isUpPressed)
        {
            direction += Vector3.up;
        }

        if (_isDownPressed)
        {
            direction += Vector3.down;
        }

        if (_isLeftPressed)
        {
            direction += Vector3.left;
        }

        if (_isRightPressed)
        {
            direction += Vector3.right;
        }

        transform.position += direction.normalized * _moveSpeed * Time.deltaTime;
        UpdateAnimation(direction);
    }

    private void UpdateAnimation(Vector3 direction)
    {
        // 대각선 이동 중에는 좌우 애니메이션을 우선한다.
        bool moveLR = direction.x != 0f;
        _spriteRenderer.flipX = direction.x < 0f;
        _animator.SetBool("MoveLR", moveLR);
        _animator.SetBool("MoveUp", !moveLR && direction.y > 0f);
        _animator.SetBool("MoveDown", !moveLR && direction.y < 0f);
    }

    private void OnDisable()
    {
        _isUpPressed = false;
        _isDownPressed = false;
        _isLeftPressed = false;
        _isRightPressed = false;
        if (_animator.isActiveAndEnabled)
        {
            UpdateAnimation(Vector3.zero);
        }

        if (_commandHub == null)
        {
            return;
        }

        _commandHub.UnregisterDown(EKeyAction.W, _upDownCommand);
        _commandHub.UnregisterUp(EKeyAction.W, _upUpCommand);

        _commandHub.UnregisterDown(EKeyAction.S, _downDownCommand);
        _commandHub.UnregisterUp(EKeyAction.S, _downUpCommand);

        _commandHub.UnregisterDown(EKeyAction.A, _leftDownCommand);
        _commandHub.UnregisterUp(EKeyAction.A, _leftUpCommand);

        _commandHub.UnregisterDown(EKeyAction.D, _rightDownCommand);
        _commandHub.UnregisterUp(EKeyAction.D, _rightUpCommand);
    }
}
