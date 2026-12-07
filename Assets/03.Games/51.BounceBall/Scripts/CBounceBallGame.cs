using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBounceBallGame : CMiniGame
{
    #region 인스펙터

    [SerializeField] private GameObject _ball;
    [SerializeField] private GameObject _dog;

    #endregion

    private TennisBallMove _ballMove;

    private void OnEnable()
    {
        if (_ball == null || !_ball.TryGetComponent(out _ballMove))
        {
            Debug.LogError("[CBounceBallGame] 인스펙터 확인");
            return;
        }

        _ballMove.OnMetDog += WinGame;
        _ballMove.OnTouchedWater += LossGame;
    }

    private void OnDisable()
    {
        if (_ballMove == null)
        {
            return;
        }

        _ballMove.OnMetDog -= WinGame;
        _ballMove.OnTouchedWater -= LossGame;
    }

    public override void StartGame()
    {
        if (_condition != EGameCondition.Ready && _condition != EGameCondition.Playing)
        {
            return;
        }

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

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }
}