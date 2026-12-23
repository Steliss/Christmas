using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CParryController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private RectTransform _track;
    [SerializeField] private RectTransform _normalZone;
    [SerializeField] private RectTransform _perfectZone;
    [SerializeField] private RectTransform _keyPanel;
    [SerializeField] private TMP_Text _keyText;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private TMP_Text _progressText;

    [SerializeField] private Image _playerImage;
    [SerializeField] private Image _opponentImage;
    [SerializeField] private GameObject _attackEffect;
    [SerializeField] private Image _impactImage;
    [SerializeField] private Sprite _playerIdle;
    [SerializeField] private Sprite _playerGuard;
    [SerializeField] private Sprite _playerHit;
    [SerializeField] private Sprite _opponentIdle;
    [SerializeField] private Sprite _opponentAttack;
    [SerializeField] private Sprite _normalImpact;
    [SerializeField] private Sprite _perfectImpact;
    [SerializeField] private Sprite _failImpact;

    [SerializeField] private float _travelTime = 2f;
    [SerializeField] private float _normalStart = 0.60f;
    [SerializeField] private float _normalEnd = 0.90f;
    [SerializeField] private float _perfectStart = 0.70f;
    [SerializeField] private float _perfectEnd = 0.80f;
    [SerializeField] private float _feedbackTime = 0.3f;

    [SerializeField] private Color _normalColor = new Color(0.41f, 0.91f, 0.64f);
    [SerializeField] private Color _perfectColor = new Color(1f, 0.81f, 0.34f);
    [SerializeField] private Color _failColor = new Color(1f, 0.38f, 0.41f);
    #endregion

    #region 내부 변수
    private EKeyAction[] _questionKeys = { EKeyAction.Q, EKeyAction.W, EKeyAction.E, EKeyAction.A, EKeyAction.S, EKeyAction.D };
    private Key[] _keyboardKeys = { Key.Q, Key.W, Key.E, Key.A, Key.S, Key.D };
    private bool[] _heldKeys = new bool[6];
    private IInputCommand[] _downCommands;
    private IInputCommand[] _upCommands;
    private CInputCommandHub _inputHub;
    private int _answerIndex;
    private int _pressedIndex = -1;
    private bool _multipleKeys;
    private float _travelProgress;
    private float _feedbackRemaining;
    #endregion

    #region 프로퍼티
    public EKeyAction AnswerKey => _questionKeys[_answerIndex];
    #endregion

    private void Awake()
    {
        if (_track == null || _normalZone == null || _perfectZone == null || _keyPanel == null ||
            _keyText == null || _resultPanel == null || _resultText == null || _progressText == null ||
            _playerImage == null || _opponentImage == null || _attackEffect == null || _impactImage == null ||
            _playerIdle == null || _playerGuard == null || _playerHit == null ||
            _opponentIdle == null || _opponentAttack == null ||
            _normalImpact == null || _perfectImpact == null || _failImpact == null)
        {
            Debug.LogError("액션 패링의 화면 참조가 연결되지 않았습니다.");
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

        _condition = EGameCondition.Ready;
        _currentValue = 0f;
        if (_travelTime <= 0f || _normalStart < 0f || _normalEnd > 1f ||
            _normalStart > _perfectStart || _perfectStart >= _perfectEnd || _perfectEnd > _normalEnd ||
            _feedbackTime < 0f)
        {
            Debug.LogError("액션 패링의 이동 시간 또는 판정 구간이 올바르지 않습니다.");
            return;
        }

        UpdateZones();
        UpdateProgressText();
        StartRound();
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
            Debug.LogError("액션 패링의 입력 커맨드 허브가 준비되지 않았습니다.");
            return;
        }

        // 시작 전에 눌린 키는 새 입력으로 세지 않는다.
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
        ShowResult("FAIL!", _failColor);
        ShowImpact(_playerHit, _failImpact);
        FinishGame(false);
    }

    private void FinishGame(bool won)
    {
        ClearPendingInput();
        UnregisterInput();
        NotifyGameEnd(won);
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

        _heldKeys[keyIndex] = true;
        if (_feedbackRemaining > 0f)
        {
            return;
        }

        // 같은 프레임에 들어온 입력과 이전부터 누른 다른 키를 함께 확인한다.
        for (int i = 0; i < _heldKeys.Length; i++)
        {
            if (i != keyIndex && _heldKeys[i])
            {
                _multipleKeys = true;
                break;
            }
        }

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

        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        UpdateZones();
        if (_feedbackRemaining > 0f)
        {
            _feedbackRemaining -= Time.deltaTime;
            if (_feedbackRemaining <= 0f)
            {
                StartRound();
            }
            return;
        }

        if (_pressedIndex != -1)
        {
            JudgeInput();
            return;
        }

        if (_travelProgress == 1f)
        {
            LossGame();
            return;
        }

        _travelProgress = Mathf.Clamp01(_travelProgress + Time.deltaTime / _travelTime);
        UpdateKeyPosition();
        if (_travelProgress >= _normalStart * 0.75f && !_attackEffect.activeSelf)
        {
            _opponentImage.sprite = _opponentAttack;
            _attackEffect.SetActive(true);
        }
        if (_travelProgress > _normalEnd)
        {
            LossGame();
        }
    }

    private void JudgeInput()
    {
        bool correct = !_multipleKeys && _pressedIndex == _answerIndex;
        ClearPendingInput();
        // 현재 화면에 보이는 키 중심을 기준으로 양쪽 경계를 포함해 판정한다.
        if (!correct || _travelProgress < _normalStart || _travelProgress > _normalEnd)
        {
            LossGame();
            return;
        }

        if (_travelProgress >= _perfectStart && _travelProgress <= _perfectEnd)
        {
            ShowResult("PERFECT!", _perfectColor);
            ShowImpact(_playerGuard, _perfectImpact);
        }
        else
        {
            ShowResult("NORMAL!", _normalColor);
            ShowImpact(_playerGuard, _normalImpact);
        }

        _currentValue += 1f;
        UpdateProgressText();
        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
        else if (_feedbackTime > 0f)
        {
            _feedbackRemaining = _feedbackTime;
        }
        else
        {
            StartRound();
        }
    }

    private void ClearPendingInput()
    {
        _pressedIndex = -1;
        _multipleKeys = false;
    }

    private void StartRound()
    {
        ClearPendingInput();
        _answerIndex = Random.Range(0, _questionKeys.Length);
        _keyText.text = AnswerKey.ToString();
        _travelProgress = 0f;
        _feedbackRemaining = 0f;
        ShowResult("", Color.white);
        _playerImage.sprite = _playerIdle;
        _opponentImage.sprite = _opponentIdle;
        _attackEffect.SetActive(false);
        _impactImage.gameObject.SetActive(false);
        UpdateKeyPosition();
    }

    private void ShowImpact(Sprite playerPose, Sprite impact)
    {
        _playerImage.sprite = playerPose;
        _opponentImage.sprite = _opponentAttack;
        _attackEffect.SetActive(false);
        _impactImage.sprite = impact;
        _impactImage.gameObject.SetActive(true);
    }

    private void UpdateZones()
    {
        SetZone(_normalZone, _normalStart, _normalEnd);
        SetZone(_perfectZone, _perfectStart, _perfectEnd);
    }

    private void SetZone(RectTransform zone, float start, float end)
    {
        float width = _track.rect.width * (end - start);
        float center = GetTrackPosition((start + end) * 0.5f);
        if (zone.sizeDelta.x != width)
        {
            zone.sizeDelta = new Vector2(width, zone.sizeDelta.y);
        }
        if (zone.anchoredPosition.x != center)
        {
            zone.anchoredPosition = new Vector2(center, zone.anchoredPosition.y);
        }
    }

    private float GetTrackPosition(float progress)
    {
        float halfWidth = _track.rect.width * 0.5f;
        return Mathf.Lerp(-halfWidth, halfWidth, progress);
    }

    private void UpdateKeyPosition()
    {
        _keyPanel.anchoredPosition = new Vector2(GetTrackPosition(_travelProgress), _keyPanel.anchoredPosition.y);
    }

    private void UpdateProgressText()
    {
        _progressText.text = (int)_currentValue + " / " + (int)_targetValue;
    }

    private void ShowResult(string message, Color color)
    {
        _resultText.text = message;
        _resultText.color = color;
        _resultPanel.SetActive(message != "");
    }
}
