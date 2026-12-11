using System;
using UnityEngine;

// 게임 상태 값
public enum EGameCondition
{
    None = 0,
    Ready,
    Playing,
    Win,
    Loss
}


// 미니게임별 관리 클래스에 상속시킬 공통 부분
public abstract class CMiniGame : MonoBehaviour
{
    [Header("게임 설정")]
    [SerializeField] protected float _gameTime = 10f;
    [SerializeField] protected float _targetValue;

    // 실행 중 변경되는 값  
    protected float _currentValue;
    protected EGameCondition _condition = EGameCondition.None;

    public event Action<bool> OnGameEnd;

    // 외부 매니저에서 확인할 값
    public float GameTime => _gameTime;
    public float TargetValue => _targetValue;
    public float CurrentValue => _currentValue;
    public EGameCondition Condition => _condition;


    public abstract void StartGame(); // 게임 시작시 초기화 관련
    public abstract void PlayingGame(); // 게임 중 로직 관련
    public abstract void WinGame(); // 게임 종료
    public abstract void LossGame(); // 게임 오버


    protected void NotifyGameEnd(bool isWin)
    {
        OnGameEnd?.Invoke(isWin);
    }

}
