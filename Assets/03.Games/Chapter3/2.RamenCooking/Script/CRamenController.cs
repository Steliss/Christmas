using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CRamenController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private TMP_Text _currentKey;
    [SerializeField] private TMP_Text _instruction;
    [SerializeField] private TMP_Text _progress;
    [SerializeField] private GameObject _stepGuide;
    [SerializeField] private SpriteRenderer _preview;
    [SerializeField] private Sprite[] _stepIcons;
    [SerializeField] private GameObject[] _hearts;

    [SerializeField] private SpriteRenderer _pot;
    [SerializeField] private Sprite _emptyPot;
    [SerializeField] private Sprite _finishedPot;
    [SerializeField] private SpriteRenderer _surface;
    [SerializeField] private Sprite _water;
    [SerializeField] private Sprite _noodles;
    [SerializeField] private Sprite _broth;
    [SerializeField] private GameObject _fire;
    [SerializeField] private GameObject _bubbles;
    [SerializeField] private GameObject _scallions;
    [SerializeField] private GameObject _egg;
    [SerializeField] private GameObject _steam;
    #endregion

    #region 내부 변수
    private string[] _cookingSteps =
    {
        "냄비 준비!", "물 붓기!", "불 켜기!", "물 끓이기!", "면 넣기!",
        "스프 넣기!", "파 넣기!", "계란 넣기!", "라면 익히기!", "불 끄기!"
    };

    private EKeyAction[] _questionKeys = { EKeyAction.W, EKeyAction.A, EKeyAction.S, EKeyAction.D };
    private Key[] _heldKeyControls = { Key.W, Key.A, Key.S, Key.D };
    private bool[] _heldKeys = new bool[4];
    private bool[] _pressedThisFrame = new bool[4];
    private CInputCommandHub _inputHub;
    private IInputCommand[] _downCommands;
    private IInputCommand[] _upCommands;
    private EKeyAction _answerKey;
    private EKeyAction _pressedKey;
    private int _pressCount;
    private bool _overlappingKeys;
    private int _mistakes;
    #endregion

    #region 프로퍼티
    public EKeyAction AnswerKey => _answerKey;
    #endregion

    private void Awake()
    {
        if (!HasCookingReferences())
        {
            Debug.LogError("라면 요리의 조리 단계 또는 표시 참조가 올바르지 않습니다.");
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

    private bool HasCookingReferences()
    {
        if (_currentKey == null || _instruction == null || _progress == null || _stepGuide == null ||
            _preview == null || _pot == null || _emptyPot == null || _finishedPot == null ||
            _surface == null || _water == null || _noodles == null || _broth == null ||
            _fire == null || _bubbles == null || _scallions == null || _egg == null || _steam == null)
        {
            return false;
        }

        if (_targetValue != _cookingSteps.Length || _stepIcons == null ||
            _stepIcons.Length != _cookingSteps.Length || _hearts == null || _hearts.Length != 3)
        {
            return false;
        }
        for (int i = 0; i < _stepIcons.Length; i++)
        {
            if (_stepIcons[i] == null)
            {
                return false;
            }
        }
        for (int i = 0; i < _hearts.Length; i++)
        {
            if (_hearts[i] == null)
            {
                return false;
            }
        }

        return true;
    }

    private void OnDisable()
    {
        _condition = EGameCondition.None;
        UnregisterInput();
        ClearPendingInput();
    }

    public override void StartGame()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        _condition = EGameCondition.Ready;
        _currentValue = 0f;
        _mistakes = 0;
        ClearPendingInput();
        _stepGuide.SetActive(true);
        UpdateCookingVisuals();
        UpdateHearts();
        GenerateQuestion();
        UpdateQuestionText();
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || !isActiveAndEnabled)
        {
            return;
        }

        if (!RegisterInput())
        {
            Debug.LogError("라면 요리의 입력 커맨드 허브가 준비되지 않았습니다.");
            return;
        }

        // 이미 누르고 있는 키는 새 입력으로 세지 않는다.
        Keyboard keyboard = Keyboard.current;
        for (int i = 0; i < _heldKeys.Length; i++)
        {
            _heldKeys[i] = keyboard != null && keyboard[_heldKeyControls[i]].isPressed;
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
        _stepGuide.SetActive(false);
        NotifyGameEnd(won);
    }

    private bool RegisterInput()
    {
        if (_inputHub != null)
        {
            return _inputHub.isActiveAndEnabled;
        }

        var inputHub = FindFirstObjectByType<CInputCommandHub>();
        if (inputHub == null || !inputHub.isActiveAndEnabled)
        {
            return false;
        }

        _inputHub = inputHub;
        for (int i = 0; i < _questionKeys.Length; i++)
        {
            _inputHub.RegisterDown(_questionKeys[i], _downCommands[i]);
            _inputHub.RegisterUp(_questionKeys[i], _upCommands[i]);
        }
        return true;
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
                _overlappingKeys = true;
                break;
            }
        }
        _heldKeys[keyIndex] = true;
        if (!_pressedThisFrame[keyIndex])
        {
            _pressedThisFrame[keyIndex] = true;
            _pressedKey = _questionKeys[keyIndex];
            _pressCount++;
        }
    }

    private void HandleKeyUp(int keyIndex)
    {
        _heldKeys[keyIndex] = false;
    }

    private void LateUpdate()
    {
        if (_condition != EGameCondition.Playing || _pressCount == 0)
        {
            return;
        }

        bool correct = _pressCount == 1 && !_overlappingKeys && _pressedKey == _answerKey;
        ClearPendingInput();

        if (!correct)
        {
            _mistakes++;
            UpdateHearts();
            if (_mistakes >= _hearts.Length)
            {
                LossGame();
            }
            return;
        }

        _currentValue += 1f;
        UpdateCookingVisuals();
        if (_currentValue >= _targetValue)
        {
            WinGame();
            return;
        }

        GenerateQuestion();
        UpdateQuestionText();
    }

    private void ClearPendingInput()
    {
        _pressCount = 0;
        _overlappingKeys = false;
        for (int i = 0; i < _pressedThisFrame.Length; i++)
        {
            _pressedThisFrame[i] = false;
        }
    }

    private void GenerateQuestion()
    {
        int questionIndex = Random.Range(0, _questionKeys.Length);
        _answerKey = _questionKeys[questionIndex];
    }

    private void UpdateQuestionText()
    {
        int step = (int)_currentValue;
        _instruction.text = _cookingSteps[step];
        _preview.sprite = _stepIcons[step];
        _currentKey.text = _answerKey.ToString();
    }

    private void UpdateCookingVisuals()
    {
        int completed = (int)_currentValue;
        _pot.enabled = completed >= 1;
        _pot.sprite = _emptyPot;
        if (completed >= 9)
        {
            _pot.sprite = _finishedPot;
        }

        _surface.enabled = completed >= 2 && completed < 9;
        _surface.sprite = _water;
        if (completed >= 6)
        {
            _surface.sprite = _broth;
        }
        else if (completed >= 5)
        {
            _surface.sprite = _noodles;
        }

        _fire.SetActive(completed >= 3 && completed < 10);
        _bubbles.SetActive(completed == 4);
        _scallions.SetActive(completed >= 7 && completed < 9);
        _egg.SetActive(completed == 8);
        _steam.SetActive(completed >= 4 && completed < 9);
        _progress.text = completed + " / " + (int)_targetValue;
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < _hearts.Length; i++)
        {
            _hearts[i].SetActive(i < _hearts.Length - _mistakes);
        }
    }
}
