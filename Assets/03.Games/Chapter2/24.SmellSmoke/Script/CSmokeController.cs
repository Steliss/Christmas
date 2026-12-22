using TMPro;
using UnityEngine;

public class CSmokeController : CMiniGame
{
    [SerializeField] private CSmokeSpawner _smokeSpawner;
    [SerializeField] private CSmokeNose _nose;
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        if (_nose == null || _smokeSpawner == null)
        {
            Debug.LogWarning("CSmokeController == null");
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
        UpdateCount();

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
        UpdateCount();

        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
    }

    private void UpdateCount()
    {
        _text.text = $"냄새 농도 {_currentValue} : 맡아야할 냄새 {_targetValue}";
    }
}
