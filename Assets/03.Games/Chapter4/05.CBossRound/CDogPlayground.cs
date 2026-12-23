using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class CDogPlayground : CMiniGame
{
    [Header("Game Setting")]
    [SerializeField] private int _clearCount= 25;
    [SerializeField] private float _pressKeyShowTime = 1.5f;

    [Header("UI ")]
    [SerializeField] private TMP_Text _keyText;
    [SerializeField] private Image _gaugeFill;

    private CInputCommandHub _commandHub;
    private CGameFlowManager _flowManager;

    private IInputCommand _wPress;
    private IInputCommand _aPress;
    private IInputCommand _sPress;
    private IInputCommand _dPress;

    private EKeyAction _targetKey;
    private int _prevKeyIndex = -1;
    private float _keyChangeTime;

    private void Awake()
    {
        _wPress = new CActionCommand(() => HandleKeyDown(EKeyAction.W)); 
        _aPress = new CActionCommand(() => HandleKeyDown(EKeyAction.A));
        _sPress = new CActionCommand(() => HandleKeyDown(EKeyAction.S));
        _dPress = new CActionCommand(() => HandleKeyDown(EKeyAction.D));

    }

    private void OnEnable()
    {
        _commandHub = FindAnyObjectByType<CInputCommandHub>();
        _flowManager = FindAnyObjectByType<CGameFlowManager>();

        if(_commandHub != null)
        {   
            _commandHub.RegisterDown(EKeyAction.W, _wPress);
            _commandHub.RegisterDown(EKeyAction.A, _aPress);
            _commandHub.RegisterDown(EKeyAction.S, _sPress);
            _commandHub.RegisterDown(EKeyAction.D, _dPress);

        }

        if(_flowManager != null)
        {
            _flowManager.OnTimerUpdated += HandleTimerUpdated;
        }



    }

    private void OnDisable()
    {
        if (_commandHub != null)
        {
            _commandHub.UnregisterDown(EKeyAction.W, _wPress);
            _commandHub.UnregisterDown(EKeyAction.A, _aPress);
            _commandHub.UnregisterDown(EKeyAction.S, _sPress);
            _commandHub.UnregisterDown(EKeyAction.D, _dPress);

        }

        if(_flowManager != null)
        {
            _flowManager.OnTimerUpdated -= HandleTimerUpdated;
        }

        _condition = EGameCondition.None;

    }



    void Start()
    {
        StartGame();
        
    }


    void Update()
    {
        PlayingGame();
    }


    public override void StartGame()
    {
        if(_condition == EGameCondition.Playing)
        {
            return;
        }

        if(_commandHub == null || _flowManager == null)
        {
            Debug.LogError("[CDogPlayGround] 인스팩터를 확인해주세요.");
            return;
        }

        _condition = EGameCondition.Playing;

        _currentValue = 0f;
        _prevKeyIndex = -1;

        UpdateGauge();
        ShowKey();

    }

    private void ShowKey()
    {
        _targetKey = PickRandomKey();
        _keyText.text = _targetKey.ToString();
        _keyChangeTime = 0f;

    }

    private EKeyAction PickRandomKey()
    {
        int keyIndex = Random.Range(0, 4);
        
        if(_prevKeyIndex == keyIndex)
        {
            keyIndex = (_prevKeyIndex + 1) % 4;
        }

        switch (keyIndex)
        {
            case 0:
                _targetKey = EKeyAction.W;
                break;

            case 1:
                _targetKey = EKeyAction.A;
                break;

            case 2:
                _targetKey = EKeyAction.S;
                break;

            case 3:
                _targetKey = EKeyAction.D;
                break;
        }

        _prevKeyIndex = keyIndex;

        return _targetKey;
    }

    private void HandleKeyDown(EKeyAction key)
    {
        if(_condition != EGameCondition.Playing)
        {
            return;
        }

        if(key == _targetKey)
        {
            _currentValue = Mathf.Min(_clearCount, _currentValue + 1f);
        }

        else
        {
            _currentValue *= 0.9f;
        }

        UpdateGauge();
    }

    private void UpdateGauge()
    {
        _gaugeFill.fillAmount = _currentValue / _clearCount;
    }

    private void HandleTimerUpdated(float remainingTime)
    {
        if(_condition != EGameCondition.Playing || remainingTime > 0f)
        {
            return;
        }

        if(_currentValue >= _clearCount)
        {
            WinGame();
        }
        
        else
        { 
            LossGame();
        }

    }

    public override void PlayingGame()
    {
        if(_condition != EGameCondition.Playing)
        {
           return;
        }

        if(_keyChangeTime >= _pressKeyShowTime)
        {
            ShowKey();
        }

        _keyChangeTime += Time.deltaTime;
    }


    public override void WinGame()
    {
        FinishGame(true);
    }


    public override void LossGame()
    {
        FinishGame(false);
    }

    private void FinishGame(bool isWin)
    {
        if(_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = isWin ? EGameCondition.Win : EGameCondition.Loss;
        NotifyGameEnd(isWin);
    }


}
