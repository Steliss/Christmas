using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBalancePlayerMovement : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private CInputCommandHub _commandHub;
    [SerializeField] private float _moveForce = 10f;

    #endregion

    #region 내부변수

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private bool _isLeftPressed;
    private bool _isRightPressed;

    private IInputCommand _leftDownCommand;
    private IInputCommand _leftUpCommand;

    private IInputCommand _rightDownCommand;
    private IInputCommand _rightUpCommand;

    #endregion

    #region 이벤트

    public event Action OnDeadZoneHit;

    #endregion


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_commandHub == null)
        {
            _commandHub = FindFirstObjectByType<CInputCommandHub>();
        }

        _leftDownCommand = new CActionCommand(() => _isLeftPressed = true);

        _leftUpCommand = new CActionCommand(() => _isLeftPressed = false);

        _rightDownCommand = new CActionCommand(() => _isRightPressed = true);

        _rightUpCommand = new CActionCommand(() => _isRightPressed = false);
    }

    private void OnEnable()
    {
        if (_commandHub == null)
        {
            Debug.LogError("[CBalancePlayerMovement] CommandHub가 연결되지 않음");
            enabled = false;
            return;
        }

        _commandHub.RegisterDown(EKeyAction.A, _leftDownCommand);
        _commandHub.RegisterUp(EKeyAction.A, _leftUpCommand);

        _commandHub.RegisterDown(EKeyAction.D, _rightDownCommand);
        _commandHub.RegisterUp(EKeyAction.D, _rightUpCommand);
    }

    private void FixedUpdate()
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

        if (direction == 0f)
        {
            return;
        }

        _rb.AddForce(Vector2.right * direction * _moveForce, ForceMode2D.Force);

        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = direction < 0f;
        }
    }

    private void OnDisable()
    {
        _isLeftPressed = false;
        _isRightPressed = false;

        if (_commandHub == null)
        {
            return;
        }

        _commandHub.UnregisterDown(EKeyAction.A, _leftDownCommand);
        _commandHub.UnregisterUp(EKeyAction.A, _leftUpCommand);

        _commandHub.UnregisterDown(EKeyAction.D, _rightDownCommand);
        _commandHub.UnregisterUp(EKeyAction.D, _rightUpCommand);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            OnDeadZoneHit?.Invoke();
        }
    }

}
