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

    private CKeyboardManager _keyboardManager;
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
        }
    }

    private void OnEnable()
    {
        _condition = EGameCondition.None;
        ConnectKeyboard();
    }

    private void OnDisable()
    {
        if (_keyboardManager == null)
        {
            return;
        }

        _keyboardManager.OnKeyDown -= HandleKeyDown;
        _keyboardManager = null;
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
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || !isActiveAndEnabled)
        {
            return;
        }

        ConnectKeyboard();
        if (_keyboardManager == null || !_keyboardManager.isActiveAndEnabled)
        {
            Debug.LogError("키보드 매니저가 준비되지 않았습니다.");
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

    private void ConnectKeyboard()
    {
        if (_keyboardManager != null)
        {
            return;
        }

        _keyboardManager = FindFirstObjectByType<CKeyboardManager>();
        if (_keyboardManager != null)
        {
            _keyboardManager.OnKeyDown += HandleKeyDown;
        }
    }

    private void GenerateQuestion()
    {
        int questionIndex = Random.Range(0, _questionKeys.Length);
        _answerKey = _questionKeys[questionIndex];
    }

    private void HandleKeyDown(EKeyAction key)
    {
        if (_condition != EGameCondition.Playing || key != _answerKey)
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
