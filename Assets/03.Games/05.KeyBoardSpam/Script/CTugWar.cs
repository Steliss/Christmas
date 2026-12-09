using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CTugWar : CMiniGame
{
    #region Inspector
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _Computer;
    [SerializeField] private Transform _rope;

    [Header("Game Info")]
    [SerializeField] private float _playTime = 10f;
    [SerializeField] private int _pushDiffer = 0;

    [Header("AI Push Info")]
    [SerializeField] private float _pushTimer = 0.3f;
    [SerializeField] private float _pushInterval = 0.2f;

    #endregion

    #region 내부변수
    private int _playerPushCount = 0;
    private int __ComputerPushCount = 0;
    private float _timeover = 0;

    #endregion

    private void Start()
    {


    }

    private void Update()
    {
        if(_playTime > _timeover)
        {

            PlayingGame();
            _playTime -= Time.deltaTime;

            return;
        }

        WinGame();
        LossGame();

    }

    private void ComputerPush()
    {
        if(_pushTimer > _pushInterval)
        {
            __ComputerPushCount++;
            _pushTimer = 0f;
        }

        _pushTimer += Time.deltaTime;
    }

    private void PlayerPush()
    {
        if(!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }

        _playerPushCount++;

    }


    public override void StartGame()
    {
        _pushTimer = 0f;
        _playerPushCount = 0;
        __ComputerPushCount = 0;


    }

    public override void PlayingGame()
    {
        ComputerPush();
        PlayerPush();

        _pushDiffer = _playerPushCount - __ComputerPushCount;
        

    }

    public override void WinGame()
    {
        if(_pushDiffer > 0)
        {
            Debug.Log("이겼다.");
        }

    }

    public override void LossGame()
    {
        if(_pushDiffer <= 0)
        {
            Debug.Log("졌다.");
        
        }

        else if(_playTime <= 0)
        {
            Debug.Log("TimeOver");
        }



    }
}
