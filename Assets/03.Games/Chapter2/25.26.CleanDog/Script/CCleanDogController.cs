using UnityEngine;
using UnityEngine.UI;

public class CCleanDogController : CMiniGame
{
    [Header("작업 대상")]
    [SerializeField] private CCleanSurface _surface;
    [SerializeField] private CCleanDogTool _tool;
    [SerializeField] private Image _progressFill;

    private void SetProgress(float value)
    {
        _currentValue = value;
        if (_progressFill != null)
        {
            _progressFill.fillAmount = Mathf.InverseLerp(0f, _targetValue, _currentValue);
        }
    }

    public override void StartGame()
    {
        _condition = EGameCondition.Ready;
        SetProgress(0f);

        if (_surface == null || _tool == null)
        {
            Debug.LogError("작업 대상과 도구를 연결해 주세요.", this);
            return;
        }

        _tool.SetTarget(_surface);

        if (_surface.IsInitialized)
        {
            _surface.ResetSurface();
        }
        else if (!_surface.Initialize())
        {
            return;
        }

        PlayingGame();
    }

    public override void PlayingGame()
    {
        _condition = EGameCondition.Playing;
        _tool.SetCanDrag(true);
    }

    private void Update()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        if (_surface == null || !_surface.IsInitialized || _tool == null)
        {
            LossGame();
            return;
        }

        SetProgress(_surface.Progress);

        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        if (_surface == null || !_surface.IsInitialized)
        {
            LossGame();
            return;
        }

        _condition = EGameCondition.Win;
        _tool.SetCanDrag(false);

        _surface.Complete();
        SetProgress(_surface.Progress);

        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _tool.SetCanDrag(false);

        if (_surface != null && _surface.IsInitialized)
        {
            SetProgress(_surface.Progress);
        }

        NotifyGameEnd(false);
    }

}
