using UnityEngine;

public class CMouseMazeController : CMiniGame
{
    [SerializeField] private CMouseMazeMap _map;
    [SerializeField] private CMouseMazeMouse _mouse;
    [SerializeField] private CMouseMazeGoal _goal;

    private int _previousMapIndex = -1;

    private void OnDisable()
    {
        if (_condition == EGameCondition.Ready || _condition == EGameCondition.Playing)
        {
            _condition = EGameCondition.None;
        }

        StopRound();
    }

    public override void StartGame()
    {
        _condition = EGameCondition.None;
        _currentValue = 0f;
        _targetValue = 1f;

        StopRound();

        if (_map == null || _mouse == null || _goal == null || CMouseMazeData.Count == 0)
        {
            Debug.LogError("미로 데이터와 인스펙터 연결을 확인해 주세요.", this);
            return;
        }

        int index = SelectMap();

        if (!_map.BuildMap(CMouseMazeData.GetMaze(index)))
        {
            return;
        }

        _previousMapIndex = index;
        _goal.OnReachGoal += WinGame;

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
        _mouse.SetCanMove(true);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _currentValue = _targetValue;
        _condition = EGameCondition.Win;

        StopRound();
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;

        StopRound();
        NotifyGameEnd(false);
    }

    // 직전 미로를 제외한 무작위 선택
    private int SelectMap()
    {
        int count = CMouseMazeData.Count;
        if (_previousMapIndex < 0 || count == 1)
        {
            return Random.Range(0, count);
        }

        int index = Random.Range(0, count - 1);

        if (index >= _previousMapIndex)
        {
            index++;
        }

        return index;
    }

    // 이동 중단 및 이벤트 구독 해제
    private void StopRound()
    {
        _goal.OnReachGoal -= WinGame;
        _mouse.SetCanMove(false);
    }
}