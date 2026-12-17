using Unity.VisualScripting;
using UnityEngine;

public class CSmellController : CMiniGame
{
    [SerializeField] private CSmokeSpawner _smokeSpawner;
    [SerializeField] private CSmellNose _nose;

    private void OnEnable()
    {
        if (_nose == null || _smokeSpawner == null)
        {
            Debug.LogWarning("CSmellController == null");
            return;
        }

        _nose.Smelled += OnSmelled;
    }

    private void OnDisable()
    {
        _nose.Smelled -= OnSmelled;
        _smokeSpawner.StopSpawning();
    }

    private void Start()
    {
        StartGame();
    }


    public override void StartGame()
    {
        _condition = EGameCondition.Ready;
        _currentValue = 0f;

        _smokeSpawner.StartSpawning();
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
        _smokeSpawner.StopSpawning();

        _condition = EGameCondition.Win;
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        _smokeSpawner.StopSpawning();

        _condition = EGameCondition.Loss;
        NotifyGameEnd(false);
    }

    private void OnSmelled()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _currentValue += 1f;
        Debug.Log($"Log Test : {_currentValue}");

        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
    }


}