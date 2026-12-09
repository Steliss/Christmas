using UnityEngine;

public class CDogSnackGame : CMiniGame
{
    #region 인스펙터

    [SerializeField] private CDogMove _dogMove;

    [SerializeField] private GameObject _dog;
    [SerializeField] private GameObject _dogFull;
    [SerializeField] private GameObject _dogWithPoop;

    #endregion


    private void OnEnable()
    {
        _condition = EGameCondition.None;
        _currentValue = 0f;

        _dog.SetActive(true);
        _dogFull.SetActive(false);
        _dogWithPoop.SetActive(false);

        _dogMove.onMetSnack += WinGame;
        _dogMove.onMetPoop += LossGame;

        StartGame();
    }


    private void OnDisable()
    {
        _dogMove.onMetSnack -= WinGame;
        _dogMove.onMetPoop -= LossGame;
    }


    public override void StartGame()
    {
        if (_condition == EGameCondition.Playing)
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

        _dogFull.transform.position = _dog.transform.position;

        _dog.SetActive(false);
        _dogFull.SetActive(true);

        _condition = EGameCondition.Win;

        NotifyGameEnd(true);
    }


    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _dogWithPoop.transform.position = _dog.transform.position;

        _dog.SetActive(false);
        _dogWithPoop.SetActive(true);


        _condition = EGameCondition.Loss;

        NotifyGameEnd(false);
    }
}