using UnityEngine;
using UnityEngine.InputSystem;

public class CSnackSortController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private SpriteRenderer _currentSnack;
    [SerializeField] private Sprite[] _snackSprites;
    #endregion

    #region 내부 변수
    private EKeyAction[] _questionKeys =
    {
        EKeyAction.A, EKeyAction.W, EKeyAction.D
    };

    private Key[] _keyboardKeys = { Key.A, Key.W, Key.D };
    private bool[] _heldKeys = new bool[3];
    private CInputCommandHub _inputHub;
    private IInputCommand[] _downCommands;
    private IInputCommand[] _upCommands;
    private int _questionIndex;
    private int _pressedIndex = -1;
    private bool _multipleKeys;
    #endregion

    #region 프로퍼티
    public EKeyAction AnswerKey => _questionKeys[_questionIndex];
    #endregion

    private void Awake()
    {
        if (_currentSnack == null || _snackSprites == null || _snackSprites.Length != _questionKeys.Length)
        {
            Debug.LogError("간식 분류기의 도형 표시가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        _downCommands = new IInputCommand[_questionKeys.Length];
        _upCommands = new IInputCommand[_questionKeys.Length];
        for (int i = 0; i < _questionKeys.Length; i++)
        {
            int keyIndex = i;
            _downCommands[i] = new CActionCommand(() => HandleKeyDown(keyIndex));
            _upCommands[i] = new CActionCommand(() => HandleKeyUp(keyIndex));
        }
    }

    private void OnDisable()
    {
        _condition = EGameCondition.None;
        ClearPendingInput();
        UnregisterInput();
    }

    public override void StartGame()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        _currentValue = 0f;
        _condition = EGameCondition.Ready;
        ClearPendingInput();
        GenerateQuestion();
        UpdateSnackVisual();
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || !isActiveAndEnabled)
        {
            return;
        }

        RegisterInput();
        if (_inputHub == null || !_inputHub.isActiveAndEnabled)
        {
            Debug.LogError("입력 커맨드 허브가 준비되지 않았습니다.");
            return;
        }

        // 시작 전에 누른 키는 새 입력으로 세지 않는다.
        Keyboard keyboard = Keyboard.current;
        for (int i = 0; i < _heldKeys.Length; i++)
        {
            _heldKeys[i] = keyboard != null && keyboard[_keyboardKeys[i]].isPressed;
        }
        _condition = EGameCondition.Playing;
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        FinishGame(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing && _condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        FinishGame(false);
    }

    private void FinishGame(bool won)
    {
        ClearPendingInput();
        UnregisterInput();
        _currentSnack.sprite = null;
        NotifyGameEnd(won);
    }

    private void RegisterInput()
    {
        if (_inputHub != null)
        {
            return;
        }

        CInputCommandHub inputHub = FindFirstObjectByType<CInputCommandHub>();
        if (inputHub == null || !inputHub.isActiveAndEnabled)
        {
            return;
        }

        _inputHub = inputHub;
        for (int i = 0; i < _questionKeys.Length; i++)
        {
            _inputHub.RegisterDown(_questionKeys[i], _downCommands[i]);
            _inputHub.RegisterUp(_questionKeys[i], _upCommands[i]);
        }
    }

    private void UnregisterInput()
    {
        if (_inputHub == null)
        {
            return;
        }

        for (int i = 0; i < _questionKeys.Length; i++)
        {
            _inputHub.UnregisterDown(_questionKeys[i], _downCommands[i]);
            _inputHub.UnregisterUp(_questionKeys[i], _upCommands[i]);
        }
        _inputHub = null;
    }

    private void GenerateQuestion()
    {
        _questionIndex = Random.Range(0, _questionKeys.Length);
    }

    private void HandleKeyDown(int keyIndex)
    {
        if (_condition != EGameCondition.Playing || _heldKeys[keyIndex])
        {
            return;
        }

        for (int i = 0; i < _heldKeys.Length; i++)
        {
            if (_heldKeys[i])
            {
                _multipleKeys = true;
                break;
            }
        }
        _heldKeys[keyIndex] = true;

        if (_pressedIndex == -1)
        {
            _pressedIndex = keyIndex;
        }
        else if (_pressedIndex != keyIndex)
        {
            _multipleKeys = true;
        }
    }

    private void HandleKeyUp(int keyIndex)
    {
        _heldKeys[keyIndex] = false;
    }

    private void LateUpdate()
    {
        if (CPauseMenu.IsPaused)
            return;

        if (_condition != EGameCondition.Playing || _pressedIndex == -1)
        {
            return;
        }

        bool correct = !_multipleKeys && _pressedIndex == _questionIndex;
        ClearPendingInput();
        if (!correct)
        {
            LossGame();
            return;
        }

        _currentValue += 1f;
        if (_currentValue >= _targetValue)
        {
            WinGame();
            return;
        }

        GenerateQuestion();
        UpdateSnackVisual();
    }

    private void ClearPendingInput()
    {
        _pressedIndex = -1;
        _multipleKeys = false;
    }

    private void UpdateSnackVisual()
    {
        _currentSnack.sprite = _snackSprites[_questionIndex];
    }
}
