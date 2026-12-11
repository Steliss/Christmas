using UnityEngine;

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

    private CInputCommandHub _inputHub;
    private IInputCommand[] _downCommands;
    private int _questionIndex;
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
        for (int i = 0; i < _questionKeys.Length; i++)
        {
            EKeyAction key = _questionKeys[i];
            _downCommands[i] = new CActionCommand(() => HandleKeyDown(key));
        }
    }

    private void OnEnable()
    {
        _condition = EGameCondition.None;
        RegisterInput();
    }

    private void OnDisable()
    {
        if (_inputHub == null)
        {
            return;
        }

        for (int i = 0; i < _questionKeys.Length; i++)
        {
            _inputHub.UnregisterDown(_questionKeys[i], _downCommands[i]);
        }

        _inputHub = null;
    }

    public override void StartGame()
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        _currentValue = 0f;
        _condition = EGameCondition.Ready;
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

        _condition = EGameCondition.Playing;
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _currentSnack.sprite = null;
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _currentSnack.sprite = null;
        NotifyGameEnd(false);
    }

    private void RegisterInput()
    {
        if (_inputHub != null)
        {
            return;
        }

        _inputHub = FindFirstObjectByType<CInputCommandHub>();
        if (_inputHub == null)
        {
            return;
        }

        for (int i = 0; i < _questionKeys.Length; i++)
        {
            _inputHub.RegisterDown(_questionKeys[i], _downCommands[i]);
        }
    }

    private void GenerateQuestion()
    {
        _questionIndex = Random.Range(0, _questionKeys.Length);
    }

    private void HandleKeyDown(EKeyAction key)
    {
        if (!isActiveAndEnabled || _condition != EGameCondition.Playing || key != AnswerKey)
        {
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

    private void UpdateSnackVisual()
    {
        _currentSnack.sprite = _snackSprites[_questionIndex];
    }
}
