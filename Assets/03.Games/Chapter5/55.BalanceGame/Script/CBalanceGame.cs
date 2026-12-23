using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBalanceGame : CMiniGame
{
    #region 인스펙터
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _winPlayer;
    [SerializeField] private GameObject _losePlayer;
    [SerializeField] private Transform _playerStartPosition;

    [SerializeField] private CBalancePlayerMovement _playerMovement;
    #endregion

    #region 내부변수

    private float _timer = 0f;

    #endregion


    private void OnEnable()
    {
        _player.transform.position = _playerStartPosition.position;
        _losePlayer.SetActive(false);
        _winPlayer.SetActive(false);
        _player.SetActive(true);
        _timer = 0f;

        _playerMovement.OnDeadZoneHit += LossGame;
    }

    private void OnDisable()
    {
        _playerMovement.OnDeadZoneHit -= LossGame;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if(_timer > 14f)
        {
            WinGame();
        }

    }


    public override void StartGame()
    {
        _condition = EGameCondition.None;



        _condition = EGameCondition.Ready;
        PlayingGame();
    }


    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready)
        {
            return;
        }

        _condition = EGameCondition.Playing;
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _losePlayer.transform.position = _player.transform.position - new Vector3(0, 1.0f, 0);
        _player.SetActive(false);
        _losePlayer.SetActive(true);

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _winPlayer.transform.position = _player.transform.position;
        _player.SetActive(false);
        _winPlayer.SetActive(true);

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);
    }


}
