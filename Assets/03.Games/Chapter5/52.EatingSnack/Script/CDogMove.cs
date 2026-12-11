using UnityEngine;

public class CDogMove : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private Animator _anim;

    [SerializeField] private Transform _dogPlace;

    #endregion

    #region 내부 변수
    private CInputCommandHub _inputHub;

    private bool _isLeftPressed;
    private bool _isRightPressed;

    private IInputCommand _leftDownCommand;
    private IInputCommand _leftUpCommand;

    private IInputCommand _rightDownCommand;
    private IInputCommand _rightUpCommand;

    private SpriteRenderer _spriteRenderer;


    #endregion


    #region 이벤트
    public event System.Action onMetSnack;
    public event System.Action onMetPoop;

    #endregion

    private void Awake()
    {
        _inputHub = FindFirstObjectByType<CInputCommandHub>();

        _leftDownCommand = new CActionCommand(() => _isLeftPressed = true);
        _leftUpCommand = new CActionCommand(() => _isLeftPressed = false);

        _rightDownCommand = new CActionCommand(() => _isRightPressed = true);
        _rightUpCommand = new CActionCommand(() => _isRightPressed = false);

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }


    private void OnEnable()
    {
        if (_inputHub == null)
        {
            Debug.LogError("[CHorizontalMover] InputHub가 연결되지 않음", this);
            enabled = false;
            return;
        }

        transform.position = _dogPlace.position;

        _inputHub.RegisterDown(EKeyAction.A, _leftDownCommand);
        _inputHub.RegisterUp(EKeyAction.A, _leftUpCommand);

        _inputHub.RegisterDown(EKeyAction.D, _rightDownCommand);
        _inputHub.RegisterUp(EKeyAction.D, _rightUpCommand);
    }


    private void Update()
    {
        float direction = 0f;

        if (_isLeftPressed)
        {
            direction -= 1f;
        }

        if (_isRightPressed)
        {
            direction += 1f;
        }

        transform.position += Vector3.right * direction * _moveSpeed * Time.deltaTime;

        if (_spriteRenderer != null && direction != 0f)
        {
            _spriteRenderer.flipX = direction < 0f;
        }

        _anim.SetBool("isMove", direction != 0f);
    }


    private void OnDisable()
    {
        _isLeftPressed = false;
        _isRightPressed = false;

        if (_inputHub == null)
        {
            return;
        }

        _inputHub.UnregisterDown(EKeyAction.A, _leftDownCommand);
        _inputHub.UnregisterUp(EKeyAction.A, _leftUpCommand);

        _inputHub.UnregisterDown(EKeyAction.D, _rightDownCommand);
        _inputHub.UnregisterUp(EKeyAction.D, _rightUpCommand);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            onMetSnack?.Invoke();
        }
        else if (other.CompareTag("Enemy"))
        {
            onMetPoop?.Invoke();
        }
    }

}