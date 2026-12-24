using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class CCatchDog : CMiniGame
{
    #region 인스펙터
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _dog;
    [SerializeField] private Transform _playerStartPosition;
    [SerializeField] private Transform _dogStartPosition;


    [SerializeField] private GameObject _winPlayer;
    [SerializeField] private GameObject _losePlayer;

    [SerializeField] private CPlayerMovement56 _playerMovement;
    #endregion


    private void OnEnable()
    {
        _player.transform.position = _playerStartPosition.position;
        _dog.transform.position = _dogStartPosition.position;

        _player.SetActive(true);
        _dog.SetActive(true);

        _winPlayer.SetActive(false);
        _losePlayer.SetActive(false);

        _playerMovement.OnDogMet += WinGame;
    }

    private void OnDisable()
    {
        _playerMovement.OnDogMet -= WinGame;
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

        _losePlayer.SetActive(true);
        _player.SetActive(false);
        _dog.SetActive(false);

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _winPlayer.SetActive(true);
        _dog.SetActive(false);
        _player.SetActive(false);

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);
    }





}
