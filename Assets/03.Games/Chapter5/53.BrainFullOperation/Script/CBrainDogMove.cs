using UnityEngine;

public class CBrainDogMove : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private float _moveSpeed = 5f;
    #endregion

    #region 내부 변수
    private CInputCommandHub _inputHub;

    private bool _isLeftPressed;
    private bool _isRightPressed;

    private IInputCommand _leftDownCommand;
    private IInputCommand _leftUpCommand;

    private IInputCommand _rightDownCommand;
    private IInputCommand _rightUpCommand;
    #endregion

    private void Awake()
    {
        _inputHub = FindFirstObjectByType<CInputCommandHub>();

        _leftDownCommand = new CActionCommand(() => _isLeftPressed = true);
        _leftUpCommand = new CActionCommand(() => _isLeftPressed = false);

        _rightDownCommand = new CActionCommand(() => _isRightPressed = true);
        _rightUpCommand = new CActionCommand(() => _isRightPressed = false);
    }

    private void OnEnable()
    {
        if (_inputHub == null)
        {
            Debug.LogError("[CBrainDogMove] InputHub가 연결되지 않음", this);
            enabled = false;
            return;
        }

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
}