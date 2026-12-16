using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CCleanFloor : CMiniGame
{
    #region 인스펙터

    [SerializeField] private GameObject _maidStartPosition;
    [SerializeField] private GameObject _maid;
    [SerializeField] private CDirty _dirty;

    [SerializeField] private GameObject _maidSuccess;
    [SerializeField] private GameObject _maidFail;

    #endregion

    #region 내부변수
    
    
    #endregion


    private void OnEnable()
    {
        _maid.SetActive(true);
        _maidFail.SetActive(false);
        _maidSuccess.SetActive(false);

        _maid.transform.position = _maidStartPosition.transform.position;

        _dirty.OnCleanCompleted += WinGame;
    }
    private void OnDisable()
    {
        _dirty.OnCleanCompleted -= WinGame;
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

        _maidFail.transform.position = _maid.transform.position;
        _maid.SetActive(false);
        _maidFail.SetActive(true);

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _maidSuccess.transform.position = _maid.transform.position;
        _maid.SetActive(false);
        _maidSuccess.SetActive(true);

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);
    }





}
