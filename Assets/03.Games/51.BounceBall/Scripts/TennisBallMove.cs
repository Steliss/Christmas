using UnityEngine;

public sealed class TennisBallMove : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private CInputCommandHub _commandHub;
    [SerializeField, Min(0f)] private float _moveSpeed = 3.5f;

    [SerializeField] private Transform _startPoint;
    [SerializeField] private GameObject _dogSad;
    [SerializeField] private GameObject _dogHappy;
    #endregion

    #region 내부변수

    private Rigidbody2D _body;
    private bool _leftPressed;
    private bool _rightPressed;

    private IInputCommand _leftDownCommand;
    private IInputCommand _leftUpCommand;
    private IInputCommand _rightDownCommand;
    private IInputCommand _rightUpCommand;

    #endregion

    #region 이벤트

    public event System.Action OnMetDog;
    public event System.Action OnTouchedWater;

    #endregion


    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();

        if (_commandHub == null)
        {
            _commandHub = FindObjectOfType<CInputCommandHub>();
        }

        _leftDownCommand = new CActionCommand(() => _leftPressed = true);
        _leftUpCommand = new CActionCommand(() => _leftPressed = false);
        _rightDownCommand = new CActionCommand(() => _rightPressed = true);
        _rightUpCommand = new CActionCommand(() => _rightPressed = false);
    }

    private void OnEnable()
    {
        if (_commandHub == null)
        {
            Debug.LogError("[TennisBallMove] CInputCommandHub가 없음");
            enabled = false;
            return;
        }

        _dogSad.SetActive(true);
        _dogHappy.SetActive(false);
        transform.position = _startPoint.position;

        _commandHub.RegisterDown(EKeyAction.A, _leftDownCommand);
        _commandHub.RegisterUp(EKeyAction.A, _leftUpCommand);
        _commandHub.RegisterDown(EKeyAction.D, _rightDownCommand);
        _commandHub.RegisterUp(EKeyAction.D, _rightUpCommand);
    }

    private void OnDisable()
    {
        if (_commandHub != null)
        {
            _commandHub.UnregisterDown(EKeyAction.A, _leftDownCommand);
            _commandHub.UnregisterUp(EKeyAction.A, _leftUpCommand);
            _commandHub.UnregisterDown(EKeyAction.D, _rightDownCommand);
            _commandHub.UnregisterUp(EKeyAction.D, _rightUpCommand);
        }

        _leftPressed = false;
        _rightPressed = false;
    }

    private void Update()
    {
        if (_body == null)
        {
            return;
        }

        float direction = (_rightPressed ? 1f : 0f) - (_leftPressed ? 1f : 0f);
        _body.velocity = new Vector2(direction * _moveSpeed, _body.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleContact(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleContact(other);
    }

    private void HandleContact(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            OnMetDog?.Invoke();
            _dogSad.SetActive(false);
            _dogHappy.SetActive(true);
            
            gameObject.SetActive(false);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Water"))
        {
            OnTouchedWater?.Invoke();
            transform.position = _startPoint.position;
        }
    }
}