using TMPro;
using UnityEngine;

public class CRamenController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private TMP_Text _currentKey;
    #endregion

    #region 내부 변수
    private EKeyAction[] _questionKeys =
    {
        EKeyAction.W, EKeyAction.A, EKeyAction.S, EKeyAction.D
    };

    private CInputCommandHub _inputHub;
    private IInputCommand[] _downCommands;
    private EKeyAction _answerKey;
    #endregion

    #region 프로퍼티
    public EKeyAction AnswerKey => _answerKey;
    #endregion

    private void Awake()
    {
        if (_currentKey == null)
        {
            Debug.LogError("라면 요리의 정답 키 표시가 연결되지 않았습니다.");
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
        UpdateQuestionText();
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
        _currentKey.text = "";
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _currentKey.text = "";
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
        int questionIndex = Random.Range(0, _questionKeys.Length);
        _answerKey = _questionKeys[questionIndex];
    }

    private void HandleKeyDown(EKeyAction key)
    {
        if (!isActiveAndEnabled || _condition != EGameCondition.Playing || key != _answerKey)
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
        UpdateQuestionText();
    }

    private void UpdateQuestionText()
    {
        _currentKey.text = _answerKey.ToString();
    }
}
