using UnityEngine;

public class CSwimming : CMiniGame
{
    [Header("Racers")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _computer;
    [SerializeField] private Transform _playerGoal;
    [SerializeField] private Transform _computerGoal;

    [Header("Race Settings")]
    [SerializeField, Min(0.01f)] private float _playerStep = 0.45f;
    [SerializeField, Min(0.01f)] private float _computerSpeed = 1.5f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip _strokeSplashSound;
    [SerializeField] private AudioClip _finishSplashSound;

    private CInputCommandHub _commandHub;
    private IInputCommand _pressA;
    private IInputCommand _pressD;
    private EKeyAction? _lastStrokeKey;
    private int _queuedStrokes;

    private Vector3 _playerStart;
    private Vector3 _computerStart;

    private void Awake()
    {
        _pressA = new CActionCommand(() => QueueStroke(EKeyAction.A));
        _pressD = new CActionCommand(() => QueueStroke(EKeyAction.D));

        if (_player != null)
        {
            _playerStart = transform.InverseTransformPoint(_player.position);
        }

        if (_computer != null)
        {
            _computerStart = transform.InverseTransformPoint(_computer.position);
        }
    }

    private void OnEnable()
    {
        _commandHub = FindAnyObjectByType<CInputCommandHub>();
        if (_commandHub != null)
        {
            _commandHub.RegisterDown(EKeyAction.A, _pressA);
            _commandHub.RegisterDown(EKeyAction.D, _pressD);
        }
    }

    private void OnDisable()
    {
        if (_commandHub != null)
        {
            _commandHub.UnregisterDown(EKeyAction.A, _pressA);
            _commandHub.UnregisterDown(EKeyAction.D, _pressD);
        }

        _queuedStrokes = 0;
        _lastStrokeKey = null;
        _condition = EGameCondition.None;
    }

    public override void StartGame()
    {
        if (!isActiveAndEnabled || _condition == EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Playing;
        _queuedStrokes = 0;
        _lastStrokeKey = null;

        if (_commandHub == null || !_commandHub.isActiveAndEnabled ||
            _player == null || _computer == null ||
            _playerGoal == null || _computerGoal == null)
        {
            Debug.LogError("[CSwimming] Check the input hub, swimmers and goal references.", this);
            LossGame();
            return;
        }

        _player.position = transform.TransformPoint(_playerStart);
        _computer.position = transform.TransformPoint(_computerStart);
    }

    private void QueueStroke(EKeyAction key)
    {
        if (_condition != EGameCondition.Playing || _lastStrokeKey == key)
        {
            return;
        }

        _lastStrokeKey = key;
        _queuedStrokes++;
    }

    private void LateUpdate()
    {
        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (MiniGamePause.IsPaused || _condition != EGameCondition.Playing)
        {
            return;
        }

        Vector3 previousPlayerPosition = _player.position;
        _player.position = Vector3.MoveTowards(
            _player.position, _playerGoal.position, _queuedStrokes * _playerStep);
        if (_player.position != previousPlayerPosition && _player.position != _playerGoal.position)
            AudioManager.Instance?.PlaySe(_strokeSplashSound);
        _queuedStrokes = 0;

        _computer.position = Vector3.MoveTowards(
            _computer.position, _computerGoal.position, _computerSpeed * Time.deltaTime);

        // Resolve both swimmers after moving them this frame so a tie favors the player.
        if (_player.position == _playerGoal.position)
        {
            AudioManager.Instance?.PlaySe(_finishSplashSound);
            WinGame();
        }
        else if (_computer.position == _computerGoal.position)
        {
            AudioManager.Instance?.PlaySe(_finishSplashSound);
            LossGame();
        }
    }

    public override void WinGame()
    {
        FinishGame(true);
    }

    public override void LossGame()
    {
        FinishGame(false);
    }

    private void FinishGame(bool isWin)
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _queuedStrokes = 0;
        _condition = isWin ? EGameCondition.Win : EGameCondition.Loss;
        NotifyGameEnd(isWin);
    }
}
