using System;
using System.Globalization;
using UnityEngine;

public class CWaterPourGame : CMiniGame, IMouseClick
{
    [SerializeField] private TextMesh _timer;
    [SerializeField] private BoxCollider2D _stopArea;
    [SerializeField] private Transform _waterSurface;
    [SerializeField] private SpriteRenderer _waterStream;
    [SerializeField, Min(0.1f)] private float _fillSeconds = 7f;


    [Header("게임 진행 중")]
    [SerializeField] private GameObject _dog;
    [SerializeField] private GameObject _character;
    [SerializeField] private GameObject _playBG;

    [Header("결과 배경")]
    [SerializeField] private GameObject _winBG;
    [SerializeField] private GameObject _earlyLoseBG;
    [SerializeField] private GameObject _lateLoseBG;

    private const int MinWinTime = 470;
    private const int MaxWinTime = 530;

    public event Action OnWin;
    public event Action OnLose;

    private double _startedAt;
    private int _centiseconds;

    private void OnEnable()
    {
        StartGame();
    }

    public void OnClick(Vector2 worldPos)
    {
        if (_stopArea.OverlapPoint(worldPos))
            StopTimer();
    }

    public override void StartGame()
    {
        _condition = EGameCondition.Ready;
        _targetValue = 5f;
        _currentValue = 0f;
        _centiseconds = 0;
        SetGameView(true);
        _stopArea.enabled = true;
        _waterStream.enabled = true;
        RenderTime(true);
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready) return;
        _startedAt = Time.timeAsDouble;
        _condition = EGameCondition.Playing;
    }

    private void Update()
    {
        if (_condition != EGameCondition.Playing) return;
        ReadTime();
        RenderTime(false);
    }

    private void ReadTime()
    {
        // 표시와 판정에 같은 0.01초 단위 기록을 사용한다.
        _centiseconds = (int)Math.Round((Time.timeAsDouble - _startedAt) * 100, MidpointRounding.AwayFromZero);
        _currentValue = _centiseconds / 100f;
    }

    private void RenderTime(bool reveal)
    {
        _timer.text = _currentValue.ToString("00.00", CultureInfo.InvariantCulture) + "초";
        Color color = _timer.color;
        color.a = reveal ? 1f : 1f - Mathf.InverseLerp(1.5f, 2.5f, _currentValue);
        _timer.color = color;

        // 그릇의 앞쪽 테두리에 수면 하단을 맞추고 뒤쪽으로 넓힌다.
        float fill = Mathf.Clamp01(_currentValue / _fillSeconds);
        float width = Mathf.Sqrt(fill);
        _waterSurface.localPosition = new Vector3(0f, 0.02f + 0.235f * fill, 0f);
        _waterSurface.localScale = new Vector3(width, fill, 1f);
    }

    public void StopTimer()
    {
        if (_condition != EGameCondition.Playing) return;
        ReadTime();
        if (_centiseconds >= MinWinTime && _centiseconds <= MaxWinTime)
            WinGame();
        else
            LossGame();
    }

    public override void WinGame()
    {
        Finish(true);
    }
    public override void LossGame()
    {
        Finish(false);
    }

    private void SetGameView(bool playing, GameObject result = null)
    {
        _dog.SetActive(playing);
        _character.SetActive(playing);
        _playBG.SetActive(playing);
        _winBG.SetActive(result == _winBG);
        _earlyLoseBG.SetActive(result == _earlyLoseBG);
        _lateLoseBG.SetActive(result == _lateLoseBG);
    }

    private void Finish(bool won)
    {
        if (_condition != EGameCondition.Playing) return;
        _condition = won ? EGameCondition.Win : EGameCondition.Loss;
        _stopArea.enabled = false;
        _waterStream.enabled = false;
        RenderTime(true);
        SetGameView(false, won ? _winBG : (_centiseconds < MinWinTime ? _earlyLoseBG : _lateLoseBG));
        if (won) OnWin?.Invoke();
        else OnLose?.Invoke();
        NotifyGameEnd(won);
    }
}
