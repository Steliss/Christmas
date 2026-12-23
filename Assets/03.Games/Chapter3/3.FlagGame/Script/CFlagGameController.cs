using TMPro;
using UnityEngine;

public class CFlagGameController : CMiniGame
{
    private enum EFlagState
    {
        Keep,
        Down,
        Up
    }

    #region 인스펙터
    [SerializeField] private TMP_Text _instructionText;
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private Transform _blueFlag;
    [SerializeField] private Transform _whiteFlag;
    [SerializeField] private float _flagRaiseDistance = 1.15f;
    [SerializeField] private float _questionDelay = 0.3f;
    #endregion

    #region 내부 변수
    private string[] _instructions =
    {
        "청기 올려!", "백기 올려!", "청기 내려!", "백기 내려!",
        "청기 올리지 말고 백기 올려!", "백기 올리지 말고 청기 올려!",
        "청기 내리지 말고 백기 내려!", "백기 내리지 말고 청기 내려!",
        "청기 백기 모두 올려!", "청기 백기 모두 내려!",
        "청기 올리고 백기 내려!", "백기 올리고 청기 내려!"
    };

	// 지시문과 동일한 인덱스로 목표 상태 및 선행 조건 관리
    private EFlagState[] _blueTargets =
    {
        EFlagState.Up, EFlagState.Keep, EFlagState.Down, EFlagState.Keep,
        EFlagState.Keep, EFlagState.Up, EFlagState.Keep, EFlagState.Down,
        EFlagState.Up, EFlagState.Down, EFlagState.Up, EFlagState.Down
    };

    private EFlagState[] _whiteTargets =
    {
        EFlagState.Keep, EFlagState.Up, EFlagState.Keep, EFlagState.Down,
        EFlagState.Up, EFlagState.Keep, EFlagState.Down, EFlagState.Keep,
        EFlagState.Up, EFlagState.Down, EFlagState.Down, EFlagState.Up
    };

    private EFlagState[] _blueRequirements =
    {
        EFlagState.Keep, EFlagState.Keep, EFlagState.Keep, EFlagState.Keep,
        EFlagState.Down, EFlagState.Keep, EFlagState.Up, EFlagState.Keep,
        EFlagState.Keep, EFlagState.Keep, EFlagState.Keep, EFlagState.Keep
    };

    private EFlagState[] _whiteRequirements =
    {
        EFlagState.Keep, EFlagState.Keep, EFlagState.Keep, EFlagState.Keep,
        EFlagState.Keep, EFlagState.Down, EFlagState.Keep, EFlagState.Up,
        EFlagState.Keep, EFlagState.Keep, EFlagState.Keep, EFlagState.Keep
    };

    private int[] _availableQuestionIndices;
    private CInputCommandHub _inputHub;
    private IInputCommand _blueCommand;
    private IInputCommand _whiteCommand;
    private Vector3 _blueDownPosition;
    private Vector3 _whiteDownPosition;
    private bool _blueUp;
    private bool _whiteUp;
    private bool _targetBlueUp;
    private bool _targetWhiteUp;
    private bool _bluePressed;
    private bool _whitePressed;
    private bool _waitingForQuestion;
    private float _remainingQuestionDelay;
    #endregion

    private void Awake()
    {
        if (_instructionText == null || _progressText == null || _blueFlag == null || _whiteFlag == null)
        {
            Debug.LogError("청기백기의 깃발 또는 텍스트가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        int questionCount = _instructions.Length;
        if (questionCount == 0 || _blueTargets.Length != questionCount || _whiteTargets.Length != questionCount ||
            _blueRequirements.Length != questionCount || _whiteRequirements.Length != questionCount)
        {
            Debug.LogError("청기백기의 지시문 배열 길이가 올바르지 않습니다.");
            enabled = false;
            return;
        }

        _blueDownPosition = _blueFlag.localPosition;
        _whiteDownPosition = _whiteFlag.localPosition;
        _availableQuestionIndices = new int[questionCount];
        _blueCommand = new CActionCommand(QueueBlueInput);
        _whiteCommand = new CActionCommand(QueueWhiteInput);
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

        _condition = EGameCondition.Ready;
        _currentValue = 0f;
        _blueUp = false;
        _whiteUp = false;
        ClearPendingInput();
        UpdateFlagPositions();
        UpdateProgress();
        GenerateQuestion();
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
            Debug.LogError("청기백기의 입력 커맨드 허브가 준비되지 않았습니다.");
            return;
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

    private void FinishGame(bool isWin)
    {
        ClearPendingInput();
        UnregisterInput();
        _instructionText.text = "";
        NotifyGameEnd(isWin);
    }

    private bool RegisterInput()
    {
        if (_inputHub != null)
        {
            return _inputHub.isActiveAndEnabled;
        }

        CInputCommandHub inputHub = FindFirstObjectByType<CInputCommandHub>();
        if (inputHub == null || !inputHub.isActiveAndEnabled)
        {
            return false;
        }

        _inputHub = inputHub;
        _inputHub.RegisterDown(EKeyAction.A, _blueCommand);
        _inputHub.RegisterDown(EKeyAction.D, _whiteCommand);
        return true;
    }

    private void UnregisterInput()
    {
        if (_inputHub == null)
        {
            return;
        }

        _inputHub.UnregisterDown(EKeyAction.A, _blueCommand);
        _inputHub.UnregisterDown(EKeyAction.D, _whiteCommand);
        _inputHub = null;
    }

    private void QueueBlueInput()
    {
        if (_condition == EGameCondition.Playing && !_waitingForQuestion)
        {
            _bluePressed = true;
        }
    }

    private void QueueWhiteInput()
    {
        if (_condition == EGameCondition.Playing && !_waitingForQuestion)
        {
            _whitePressed = true;
        }
    }

    private void Update()
    {
        if (!_waitingForQuestion)
        {
            return;
        }

        _remainingQuestionDelay -= Time.deltaTime;
        if (_remainingQuestionDelay <= 0f)
        {
            GenerateQuestion();
            _waitingForQuestion = false;
        }
    }

    private void LateUpdate()
    {
        if (_condition != EGameCondition.Playing || (!_bluePressed && !_whitePressed))
        {
            return;
        }

        // 같은 프레임에 들어온 두 입력을 모두 적용한 뒤 판정
        bool hasWrongInput = false;
        if (_bluePressed)
        {
            _blueUp = !_blueUp;
            hasWrongInput = _blueUp != _targetBlueUp;
        }
        if (_whitePressed)
        {
            _whiteUp = !_whiteUp;
            hasWrongInput = hasWrongInput || _whiteUp != _targetWhiteUp;
        }

        _bluePressed = false;
        _whitePressed = false;
        UpdateFlagPositions();

        if (hasWrongInput)
        {
            LossGame();
            return;
        }
        if (_blueUp != _targetBlueUp || _whiteUp != _targetWhiteUp)
        {
            return;
        }

        _currentValue += 1f;
        UpdateProgress();
        if (_currentValue >= _targetValue)
        {
            WinGame();
            return;
        }

        _instructionText.text = "";
        _waitingForQuestion = true;
        _remainingQuestionDelay = _questionDelay;
    }

    private void GenerateQuestion()
    {
        int availableCount = 0;
        for (int questionIndex = 0; questionIndex < _instructions.Length; questionIndex++)
        {
            if (IsQuestionAvailable(questionIndex))
            {
                _availableQuestionIndices[availableCount] = questionIndex;
                availableCount++;
            }
        }

        int selectedIndex = _availableQuestionIndices[Random.Range(0, availableCount)];
        _targetBlueUp = GetTargetState(_blueTargets[selectedIndex], _blueUp);
        _targetWhiteUp = GetTargetState(_whiteTargets[selectedIndex], _whiteUp);
        _instructionText.text = _instructions[selectedIndex];
    }

    private bool IsQuestionAvailable(int questionIndex)
    {
        if (GetTargetState(_blueRequirements[questionIndex], _blueUp) != _blueUp ||
            GetTargetState(_whiteRequirements[questionIndex], _whiteUp) != _whiteUp)
        {
            return false;
        }

        return GetTargetState(_blueTargets[questionIndex], _blueUp) != _blueUp ||
               GetTargetState(_whiteTargets[questionIndex], _whiteUp) != _whiteUp;
    }

    private bool GetTargetState(EFlagState state, bool currentUp)
    {
        if (state == EFlagState.Keep)
        {
            return currentUp;
        }

        return state == EFlagState.Up;
    }

    private void ClearPendingInput()
    {
        _bluePressed = false;
        _whitePressed = false;
        _waitingForQuestion = false;
        _remainingQuestionDelay = 0f;
    }

    private void UpdateFlagPositions()
    {
        _blueFlag.localPosition = _blueDownPosition;
        _whiteFlag.localPosition = _whiteDownPosition;
        if (_blueUp)
        {
            _blueFlag.localPosition += Vector3.up * _flagRaiseDistance;
        }
        if (_whiteUp)
        {
            _whiteFlag.localPosition += Vector3.up * _flagRaiseDistance;
        }
    }

    private void UpdateProgress()
    {
        _progressText.text = _currentValue + " / " + _targetValue;
    }
}
