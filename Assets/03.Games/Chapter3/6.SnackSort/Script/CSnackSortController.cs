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

    private CKeyboardManager _keyboardManager;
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
        UpdateSnackVisual();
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
        _questionIndex = Random.Range(0, _questionKeys.Length);
    }

    private void HandleKeyDown(EKeyAction key)
    {
        if (_condition != EGameCondition.Playing || key != AnswerKey)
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
