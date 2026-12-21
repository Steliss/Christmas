using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CSwimming : CMiniGame
{
    #region 인스팩터
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _com;

    [Header("Player Move Info")]
    [SerializeField] private Transform _playerGoal;
    [SerializeField] private Vector3 _startPlayerPos;
    [SerializeField] private float _movePlayer = 1.0f;

    [Header("Com Move Info")]
    [SerializeField] private Transform _comGoal;
    [SerializeField] private Vector3 _startComPos;
    [SerializeField] private float _moveSpeed = 1.0f;
    [SerializeField] private float _interval = 0.25f;
    #endregion

    #region 내부변수
    private CInputCommandHub _inputHub;
    private IInputCommand _pressA;
    private IInputCommand _pressD;

    
    private EKeyAction _lastAction;

    private bool _isPressA;
    private bool _isPressD;

    #endregion



    private void Awake()
    {
        _pressA = new CActionCommand(() => _isPressA = true);
        _pressD = new CActionCommand(() => _isPressD = true);

    }

    private void OnEnable()
    {
        _inputHub = FindAnyObjectByType<CInputCommandHub>();

        if(_inputHub == null)
        {
            Debug.LogWarning("[CSwimming] 씬에서 CInputCommandHub를 찾지 못함");
            return;
        }

        _inputHub.RegisterDown(EKeyAction.A, _pressA);
        _inputHub.RegisterDown(EKeyAction.D, _pressD);

    }

    private void OnDisable()
    {
        if(_inputHub == null)
        {
            return;
        }

        _inputHub.UnregisterDown(EKeyAction.A, _pressA);
        _inputHub.UnregisterDown(EKeyAction.D, _pressD);

    }


    void Start()
    {
        StartGame();
        
    }


    void Update()
    {
        if(_condition == EGameCondition.Playing)
        {
            PlayingGame();

        }
    }

    private void ComputerMove()
    {
        float dps = _moveSpeed * _interval;

        _com.transform.position = Vector3.MoveTowards
            (
                _com.transform.position,
                _comGoal.transform.position,
                dps * Time.deltaTime
            );

    }
    
    private void PlayerMove()
    {
        bool isPressA = _isPressA;
        bool isPressD = _isPressD;

        _isPressA = false;
        _isPressD = false;

        if (isPressD == isPressA)
        {
            return; // 입력이 없거나 A와 D가 같은 프레임에 들어올 경우
        }

        EKeyAction pressKey = isPressA ? EKeyAction.A : EKeyAction.D;
        if (_lastAction == pressKey)
        {
            return; // A & A or D & D 인 경우 
        }


        _lastAction = pressKey;

        _currentValue++;

        _player.transform.position = Vector3.MoveTowards
            (
                _player.transform.position,
                _playerGoal.position,
                _movePlayer * Time.deltaTime
            );
    }


    public override void PlayingGame()
    {
        PlayerMove();
        ComputerMove();

        if(_player.transform.position == _playerGoal.position)
        {
            WinGame();
        }

        else if(_com.transform.position == _comGoal.position)
        {
            LossGame();
        }


       

    }

    public override void StartGame()
    {
        _currentValue = 0;
        _isPressA = false;
        _isPressD = false;
        _condition = EGameCondition.Playing;

        if(_player == null || _playerGoal == null)
        {
            Debug.LogError("[CSwimming]의 Player와 Goal을 지정이 안되어 있습니다.");
            LossGame();
            return;
        }

        _player.transform.position = _startPlayerPos; 
        _com.transform.position = _startComPos;


    }

    public override void WinGame()
    {
        if(_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);


    }

    public override void LossGame()
    {
        if(_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }




}
