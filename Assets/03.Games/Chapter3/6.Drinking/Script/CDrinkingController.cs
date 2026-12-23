using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CDrinkingController : CMiniGame
{
    private enum EOrderPhase
    {
        Preview,
        Input,
        Transition
    }

    #region 인스펙터
    [SerializeField] private int[] _roundOrders = { 4, 5 };
    [SerializeField] private float[] _previewTimes = { 2.5f, 3f };
    [SerializeField] private float _transitionTime = 0.3f;
    [SerializeField] private Sprite[] _drinks;
    [SerializeField] private TMP_Text[] _drinkGuideNames;
    [SerializeField] private GameObject[] _slots;
    [SerializeField] private Image[] _orderImages;
    [SerializeField] private TMP_Text[] _orderNames;
    [SerializeField] private TMP_Text[] _hiddenMarks;
    [SerializeField] private TMP_Text _instruction;
    [SerializeField] private TMP_Text _roundText;
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private Image _boss;
    [SerializeField] private Sprite _bossIdle;
    [SerializeField] private Sprite _bossOrdering;
    [SerializeField] private Sprite _bossSatisfied;
    [SerializeField] private Sprite _bossSurprised;
    #endregion

    #region 내부 변수
    private EKeyAction[] _drinkKeys = { EKeyAction.Q, EKeyAction.W, EKeyAction.E, EKeyAction.A, EKeyAction.S, EKeyAction.D };
    private Key[] _keyboardKeys = { Key.Q, Key.W, Key.E, Key.A, Key.S, Key.D };
    private int[] _order = new int[6];
    private bool[] _heldKeys = new bool[6];
    private CInputCommandHub _inputHub;
    private IInputCommand[] _downCommands;
    private IInputCommand[] _upCommands;
    private int _orderLength;
    private int _served;
    private int _pressedIndex = -1;
    private bool _multipleKeys;
    private EOrderPhase _phase;
    private float _phaseTime;
    #endregion

    private void Awake()
    {
        if (!HasReferences())
        {
            Debug.LogError("술 따르기의 화면 참조가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        _downCommands = new IInputCommand[_drinkKeys.Length];
        _upCommands = new IInputCommand[_drinkKeys.Length];
        for (int i = 0; i < _drinkKeys.Length; i++)
        {
            int keyIndex = i;
            _downCommands[i] = new CActionCommand(() => HandleKeyDown(keyIndex));
            _upCommands[i] = new CActionCommand(() => HandleKeyUp(keyIndex));
        }
    }

    private bool HasReferences()
    {
        if (_instruction == null || _roundText == null || _progressText == null || _boss == null ||
            _bossIdle == null || _bossOrdering == null || _bossSatisfied == null || _bossSurprised == null ||
            _drinks == null || _drinkGuideNames == null || _slots == null ||
            _orderImages == null || _orderNames == null || _hiddenMarks == null ||
            _drinks.Length != _drinkKeys.Length || _drinkGuideNames.Length != _drinks.Length ||
            _slots.Length != _drinkKeys.Length || _orderNames.Length != _slots.Length ||
            _orderImages.Length != _slots.Length || _hiddenMarks.Length != _slots.Length)
        {
            return false;
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_drinks[i] == null || _drinkGuideNames[i] == null || _slots[i] == null ||
                _orderImages[i] == null || _orderNames[i] == null || _hiddenMarks[i] == null)
            {
                return false;
            }
        }
        return true;
    }

    private bool HasRoundSettings()
    {
        if (_roundOrders == null || _previewTimes == null || _roundOrders.Length == 0 ||
            _roundOrders.Length != _targetValue || _previewTimes.Length != _roundOrders.Length ||
            _transitionTime < 0f)
        {
            return false;
        }

        for (int i = 0; i < _roundOrders.Length; i++)
        {
            if (_roundOrders[i] < 1 || _roundOrders[i] > _drinkKeys.Length || _previewTimes[i] <= 0f)
            {
                return false;
            }
        }
        return true;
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
        if (!HasRoundSettings())
        {
            Debug.LogError("술 따르기의 라운드 설정이 올바르지 않습니다.");
            return;
        }

        StartRound();
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready || !isActiveAndEnabled)
        {
            return;
        }

        if (_inputHub == null)
        {
            _inputHub = FindFirstObjectByType<CInputCommandHub>();
        }
        if (_inputHub == null || !_inputHub.isActiveAndEnabled)
        {
            Debug.LogError("술 따르기의 입력 커맨드 허브가 준비되지 않았습니다.");
            return;
        }

        for (int i = 0; i < _drinkKeys.Length; i++)
        {
            _inputHub.RegisterDown(_drinkKeys[i], _downCommands[i]);
            _inputHub.RegisterUp(_drinkKeys[i], _upCommands[i]);
        }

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
        _phase = EOrderPhase.Input;
        _boss.sprite = _bossSurprised;
        _instruction.text = "주문 실패!";
        UpdateOrderDisplay();
        FinishGame(false);
    }

    private void FinishGame(bool won)
    {
        ClearPendingInput();
        UnregisterInput();
        NotifyGameEnd(won);
    }

    private void UnregisterInput()
    {
        if (_inputHub == null)
        {
            return;
        }

        for (int i = 0; i < _drinkKeys.Length; i++)
        {
            _inputHub.UnregisterDown(_drinkKeys[i], _downCommands[i]);
            _inputHub.UnregisterUp(_drinkKeys[i], _upCommands[i]);
        }
        _inputHub = null;
    }

    private void StartRound()
    {
        int round = (int)_currentValue;
        _orderLength = _roundOrders[round];
        _served = 0;
        _phase = EOrderPhase.Preview;
        _phaseTime = _previewTimes[round];
        ClearPendingInput();

        for (int i = 0; i < _order.Length; i++)
        {
            _order[i] = i;
        }
        for (int i = 0; i < _orderLength; i++)
        {
            int pick = Random.Range(i, _order.Length);
            int drink = _order[i];
            _order[i] = _order[pick];
            _order[pick] = drink;
        }

        _boss.sprite = _bossOrdering;
        _instruction.text = "주문을 기억하세요";
        _roundText.text = "라운드 " + (round + 1) + " / " + _roundOrders.Length;
        UpdateOrderDisplay();
    }

    private void Update()
    {
        if (CPauseMenu.IsPaused)
            return;

        if (_condition != EGameCondition.Playing || _phase == EOrderPhase.Input)
        {
            return;
        }

        _phaseTime -= Time.deltaTime;
        if (_phaseTime > 0f)
        {
            return;
        }

        if (_phase == EOrderPhase.Transition)
        {
            StartRound();
        }
        else
        {
            _phase = EOrderPhase.Input;
            ClearPendingInput();
            _boss.sprite = _bossIdle;
            _instruction.text = "기억한 순서대로 입력하세요";
            UpdateOrderDisplay();
        }
    }

    private void HandleKeyDown(int keyIndex)
    {
        if (_condition != EGameCondition.Playing || _heldKeys[keyIndex])
        {
            return;
        }

        _heldKeys[keyIndex] = true;
        if (_phase != EOrderPhase.Input)
        {
            return;
        }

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

        if (_condition != EGameCondition.Playing || _phase != EOrderPhase.Input || _pressedIndex == -1)
        {
            return;
        }

        bool correct = !_multipleKeys && _pressedIndex == _order[_served];
        ClearPendingInput();
        if (!correct)
        {
            LossGame();
            return;
        }

        _served++;
        UpdateOrderDisplay();
        if (_served < _orderLength)
        {
            return;
        }

        _currentValue += 1f;
        _boss.sprite = _bossSatisfied;
        _instruction.text = "주문 완료!";
        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
        else
        {
            _phase = EOrderPhase.Transition;
            _phaseTime = _transitionTime;
        }
    }

    private void ClearPendingInput()
    {
        _pressedIndex = -1;
        _multipleKeys = false;
    }

    private void UpdateOrderDisplay()
    {
        _progressText.text = _served + " / " + _orderLength;
        for (int i = 0; i < _slots.Length; i++)
        {
            bool active = i < _orderLength;
            _slots[i].SetActive(active);
            if (active && (_phase == EOrderPhase.Preview || i < _served))
            {
                int drinkIndex = _order[i];
                _orderImages[i].sprite = _drinks[drinkIndex];
                _orderImages[i].enabled = true;
                _orderNames[i].text = _drinkGuideNames[drinkIndex].text;
                _orderNames[i].enabled = true;
                _hiddenMarks[i].enabled = false;
            }
            else
            {
                _orderImages[i].sprite = null;
                _orderImages[i].enabled = false;
                _orderNames[i].text = string.Empty;
                _orderNames[i].enabled = false;
                _hiddenMarks[i].enabled = active;
            }
        }
    }
}
