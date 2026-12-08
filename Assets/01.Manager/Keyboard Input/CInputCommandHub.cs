using System.Collections.Generic;
using UnityEngine;

public class CInputCommandHub : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private CKeyboardManager _keyboardManager;

    #endregion

    #region 내부 변수

    private readonly Dictionary<EKeyAction, List<IInputCommand>> _downCommands = new();

    private readonly Dictionary<EKeyAction, List<IInputCommand>> _upCommands = new();

    #endregion


    private void OnEnable()
    {
        if (_keyboardManager == null)
        {
            Debug.LogError("[CInputCommandHub] InputManager가 연결안됨");
            enabled = false;
            return;
        }

        _keyboardManager.OnKeyDown += HandleKeyDown;
        _keyboardManager.OnKeyUp += HandleKeyUp;
    }

    private void OnDisable()
    {
        if (_keyboardManager == null)
        {
            return;
        }

        _keyboardManager.OnKeyDown -= HandleKeyDown;
        _keyboardManager.OnKeyUp -= HandleKeyUp;
    }


    private void HandleKeyDown(EKeyAction key)
    {
        if (!_downCommands.TryGetValue(key, out var commands))
        {
            return;
        }

        foreach (var command in commands.ToArray())
        {
            command.Execute();
        }
    }

    private void HandleKeyUp(EKeyAction key)
    {
        if (!_upCommands.TryGetValue(key, out var commands))
        {
            return;
        }

        foreach (var command in commands.ToArray())
        {
            command.Execute();
        }
    }


    public void RegisterDown(EKeyAction key, IInputCommand command)
    {
        if (command == null)
        {
            return;
        }

        if (!_downCommands.TryGetValue(key, out var commands))
        {
            commands = new List<IInputCommand>();
            _downCommands.Add(key, commands);
        }

        if (!commands.Contains(command))
        {
            commands.Add(command);
        }
    }


    public void RegisterUp(EKeyAction key, IInputCommand command)
    {
        if (command == null)
        {
            return;
        }

        if (!_upCommands.TryGetValue(key, out var commands))
        {
            commands = new List<IInputCommand>();
            _upCommands.Add(key, commands);
        }

        if (!commands.Contains(command))
        {
            commands.Add(command);
        }
    }


    public void UnregisterDown(EKeyAction key, IInputCommand command)
    {
        if (!_downCommands.TryGetValue(key, out var commands))
        {
            return;
        }

        commands.Remove(command);

        if (commands.Count == 0)
        {
            _downCommands.Remove(key);
        }
    }

    public void UnregisterUp(EKeyAction key, IInputCommand command)
    {
        if (!_upCommands.TryGetValue(key, out var commands))
        {
            return;
        }

        commands.Remove(command);

        if (commands.Count == 0)
        {
            _upCommands.Remove(key);
        }
    }
}
