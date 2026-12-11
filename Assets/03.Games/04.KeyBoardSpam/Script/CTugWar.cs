using UnityEngine;

public class CTugWar : CMiniGame
{
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _Computer;
    [SerializeField] private Transform _rope;

    [Header("Game Info")]
    [SerializeField] private float _playTime = 10f;
    [SerializeField] private int _pushDiffer;

    [Header("AI Push Info")]
    [SerializeField] private float _pushTimer = 0.3f;
    [SerializeField] private float _pushInterval = 0.2f;

    private int _playerPushCount;
    private int _computerPushCount;
    private Animator _heroAnimator;
    private Animator _goldenDogAnimator;

    private void Start()
    {
        if (_condition == EGameCondition.None)
        {
            StartGame();
        }
    }

    private void Update()
    {
        if (_condition == EGameCondition.Playing)
        {
            PlayingGame();
        }
    }

    private void ComputerPush()
    {
        if (_pushTimer > _pushInterval)
        {
            _computerPushCount++;
            _pushTimer = 0f;
            if (_goldenDogAnimator != null)
            {
                _goldenDogAnimator.Play("Base Layer.Pull", 0, 0f);
            }
        }

        _pushTimer += Time.deltaTime;
    }

    private void PlayerPush()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }

        _playerPushCount++;
        if (_heroAnimator != null)
        {
            _heroAnimator.Play("Base Layer.Pull", 0, 0f);
        }
    }

    public override void StartGame()
    {
        _pushTimer = 0f;
        _playerPushCount = 0;
        _computerPushCount = 0;
        _pushDiffer = 0;
        _heroAnimator = _player != null ? _player.GetComponent<Animator>() : null;
        _goldenDogAnimator = _Computer != null ? _Computer.GetComponent<Animator>() : null;

        if (_heroAnimator != null)
        {
            _heroAnimator.Play("Base Layer.Idle", 0, 0f);
        }
        if (_goldenDogAnimator != null)
        {
            _goldenDogAnimator.Play("Base Layer.Idle", 0, 0f);
        }
        _condition = EGameCondition.Playing;
    }

    public override void PlayingGame()
    {
        ComputerPush();
        PlayerPush();
        _pushDiffer = _playerPushCount - _computerPushCount;
    }

    public override void WinGame()
    {
        _condition = EGameCondition.Win;
        if (_pushDiffer > 0)
        {
            Debug.Log("이겼다.");
        }
    }

    public override void LossGame()
    {
        _condition = EGameCondition.Loss;
        if (_pushDiffer <= 0)
        {
            Debug.Log("졌다.");
        }
        else if (_playTime <= 0)
        {
            Debug.Log("TimeOver");
        }
    }
}

