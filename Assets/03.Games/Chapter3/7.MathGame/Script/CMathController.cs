using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CMathController : CMiniGame
{
    #region 인스펙터
    [SerializeField] private TMP_Text _questionText;
    #endregion

    #region 내부 변수
    private Key[] _numberKeys =
    {
        Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    private Key[] _numpadKeys =
    {
        Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
        Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
    };

    private int _left;
    private int _right;
    private int _answer;
    private string _symbol;
    #endregion

    private void Awake()
    {
        if (_questionText == null)
        {
            Debug.LogError("사칙연산 수식 표시가 연결되지 않았습니다.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        _condition = EGameCondition.None;
    }

    private void Update()
    {
        if (_condition == EGameCondition.Playing)
        {
            CheckNumberInput();
        }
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

        _condition = EGameCondition.Playing;
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _questionText.text = "";
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _questionText.text = "";
        NotifyGameEnd(false);
    }

    private void GenerateQuestion()
    {
        switch (Random.Range(0, 4))
        {
            case 0:
                _left = Random.Range(1, 9);
                _right = Random.Range(1, 10 - _left);
                _answer = _left + _right;
                _symbol = "+";
                break;
            case 1:
                _left = Random.Range(1, 10);
                _right = Random.Range(1, _left + 1);
                _answer = _left - _right;
                _symbol = "-";
                break;
            case 2:
                _left = Random.Range(1, 10);
                _right = Random.Range(1, 9 / _left + 1);
                _answer = _left * _right;
                _symbol = "×";
                break;
            default:
                _answer = Random.Range(1, 10);
                _right = Random.Range(2, 6);
                _left = _answer * _right;
                _symbol = "÷";
                break;
        }
    }

    private void CheckNumberInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        for (int number = 0; number < _numberKeys.Length; number++)
        {
            if (keyboard[_numberKeys[number]].wasPressedThisFrame ||
                keyboard[_numpadKeys[number]].wasPressedThisFrame)
            {
                CheckAnswer(number);
                return;
            }
        }
    }

    private void CheckAnswer(int number)
    {
        if (number != _answer)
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
        _questionText.text = _left + " " + _symbol + " " + _right + " = ?";
    }
}
