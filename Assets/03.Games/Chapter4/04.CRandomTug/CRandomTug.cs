using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using Random = UnityEngine.Random;

public class CRandomTug : CMiniGame
{

    [Header("줄다리기")]
    [UnityEngine.Serialization.FormerlySerializedAs("_rope")]
    [SerializeField] private Transform _pullGroup;
    [SerializeField] private Transform _playerGoal;
    [SerializeField] private Transform _computerGoal;
    [SerializeField] private float _playerPull = 0.06f;
    [SerializeField] private float _comPullInterval = 0.2f;

    [Header("누를 키")]
    [SerializeField] private TMP_Text _KeyText;

    [Header("Lead Gauge")]
    [SerializeField] private RectTransform _playerLeadFill;
    [SerializeField] private RectTransform _computerLeadFill;
    [SerializeField] private TMP_Text _leadLabel;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip _keyPromptSound;
    [SerializeField] private AudioClip _ropePullSound;

    private CGameFlowManager _flowManager;
    private CInputCommandHub _commandHub;
    private IInputCommand _wPress;
    private IInputCommand _aPress;
    private IInputCommand _sPress;
    private IInputCommand _dPress;


    private EKeyAction _targetKey;
    private float _keyChangeTime;
    private int _prevKeyIndex = -1;

    private int _playerPullCount;
    private int _computerPullCount;
    private float _computerPullTimer;

    private int PullDifference => _playerPullCount - _computerPullCount;


    private void Awake()
    {
        _wPress = new CActionCommand(() => HandleKeyDown(EKeyAction.W));
        _aPress = new CActionCommand(() => HandleKeyDown(EKeyAction.A));
        _sPress = new CActionCommand(() => HandleKeyDown(EKeyAction.S));
        _dPress = new CActionCommand(() => HandleKeyDown(EKeyAction.D));

    }

    private void OnEnable()
    {
        _flowManager = FindAnyObjectByType<CGameFlowManager>();
        _commandHub = FindAnyObjectByType<CInputCommandHub>();

        if(_commandHub == null)
        {
            return;
        }

        _commandHub.RegisterDown(EKeyAction.W, _wPress);
        _commandHub.RegisterDown(EKeyAction.A, _aPress);
        _commandHub.RegisterDown(EKeyAction.S, _sPress);
        _commandHub.RegisterDown(EKeyAction.D, _dPress);

        if(_flowManager != null)
        {
            _flowManager.OnTimerUpdated += HandleTimerUpdated;
        }

    }

    private void OnDisable()
    {
        if(_commandHub != null)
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


    public override void PlayingGame()
    {
        if (MiniGamePause.IsPaused || _condition != EGameCondition.Playing)
        {
            return;
        }

        if (Time.time >= _keyChangeTime)
        {
            ShowKey();
        }

        if(_computerPullTimer >= _comPullInterval)
        {
            _computerPullTimer = 0f;
            _computerPullCount++;
            UpdatePullFeedback();
        }

        _computerPullTimer += Time.deltaTime;
    }

    public override void StartGame()
    {
        if(_pullGroup == null || _playerGoal == null || _computerGoal == null)
        {
            Debug.LogWarning("[CRandomTug]의 인스팩터가 비어 있습니다.");

            return;
        }

        if (!isActiveAndEnabled || _condition == EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Playing;

        _playerPullCount = 0;
        _computerPullCount = 0;
        _computerPullTimer = 0f;
        _prevKeyIndex = -1;
        UpdatePullFeedback();
        ShowKey();
    }

    public override void WinGame()
    {
        FinishGame(true);
    }


    public override void LossGame()
    {
        FinishGame(false);
    }

    private EKeyAction PickRandomKey()
    {
        int pressKeyIndex = Random.Range(0, 4);

        if (pressKeyIndex == _prevKeyIndex)
        {
            pressKeyIndex = (_prevKeyIndex + 1) % 4;
            
        }

        switch (pressKeyIndex)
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

        _prevKeyIndex = pressKeyIndex;

        return _targetKey;


    }


    private void HandleKeyDown(EKeyAction key)
    {
        if(_condition == EGameCondition.Playing && key == _targetKey)
        {
            _playerPullCount++;
            AudioManager.Instance?.PlaySe(_ropePullSound);
            UpdatePullFeedback();
        }


    }

    private void UpdatePullFeedback()
    {
        int difference = PullDifference;
        _currentValue = Mathf.Clamp01(0.5f + difference * _playerPull);
        RopePosition();
        TugLeadGauge.SetDifference(difference, _playerLeadFill, _computerLeadFill, _leadLabel);
    }

    private void RopePosition()
    {
        _pullGroup.position = Vector3.Lerp
            (
                _computerGoal.position,
                _playerGoal.position,
                _currentValue
            );

    }

    private void ShowKey()
    {
        _targetKey = PickRandomKey();
        _KeyText.text = _targetKey.ToString();
        AudioManager.Instance?.PlaySe(_keyPromptSound);
        _keyChangeTime = Time.time + Random.Range(1f, 2f);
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


    private void HandleTimerUpdated(float remainingTime)
    {
        if(_condition!= EGameCondition.Playing || remainingTime > 0f)
        {
            return;
        }

        if(PullDifference > 0)
        {
            WinGame();
        }

        else
        {
            LossGame();
        }



    }

}
