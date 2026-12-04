using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum EKeyAction
{
    W,
    A,
    S,
    D,
    Q,
    E,
    Space
}

public class CKeyboardManager : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private InputActionAsset _inputActions;

    #endregion

    #region 내부 변수

    private InputActionMap _keyboardMap;

    #endregion

    #region 이벤트

    public event Action<EKeyAction> OnKeyDown;
    public event Action<EKeyAction> OnKeyUp;

    #endregion


    private void Awake()
    {
        if (_inputActions == null)
        {
            Debug.LogError("InputAction이 없음", this);
            enabled = false;
            return;
        }

        _keyboardMap = _inputActions.FindActionMap("Keyboard");

        if (_keyboardMap == null)
        {
            Debug.LogError("ActionMap이 없음", this);
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (_keyboardMap == null)
        {
            return;
        }

        foreach (InputAction action in _keyboardMap.actions)
        {
            action.performed += HandleKeyDown;
            action.canceled += HandleKeyUp;
        }

        _keyboardMap.Enable();
    }

    private void OnDisable()
    {
        if (_keyboardMap == null)
        {
            return;
        }

        _keyboardMap.Disable();

        foreach (InputAction action in _keyboardMap.actions)
        {
            action.performed -= HandleKeyDown;
            action.canceled -= HandleKeyUp;
        }
    }



    private void HandleKeyDown(InputAction.CallbackContext context)
    {
        if (Enum.TryParse(context.action.name, out EKeyAction key))
        {
            OnKeyDown?.Invoke(key);
        }
    }

    private void HandleKeyUp(InputAction.CallbackContext context)
    {
        if (Enum.TryParse(context.action.name, out EKeyAction key))
        {
            OnKeyUp?.Invoke(key);
        }
    }


}