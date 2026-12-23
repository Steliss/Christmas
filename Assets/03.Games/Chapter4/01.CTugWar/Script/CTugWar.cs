using UnityEngine;
using UnityEngine.InputSystem;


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

    private CGameFlowManager _GFM;

    private Animator _MinAnimator;
    private Animator _KongEAnimator;


    private void OnEnable()
    {
        _GFM = FindObjectOfType<CGameFlowManager>();
        if(_GFM != null)
        {
            _GFM.OnTimerUpdated += HandleTimerUpdated;
        }
    }

    private void OnDisable()
    {
        if(_GFM != null)
        {
            _GFM.OnTimerUpdated -= HandleTimerUpdated;
        }

    }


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
            if (_KongEAnimator != null)
            {
                _KongEAnimator.Play("Base Layer.Pull", 0, 0f);
            }
        }

        _pushTimer += Time.deltaTime;
    }

    private void PlayerPush()
    {
        if (Keyboard.current?.spaceKey.wasPressedThisFrame != true)
        {
            return;
        }

        _playerPushCount++;
        if (_MinAnimator != null)
        {
            _MinAnimator.Play("Base Layer.Pull", 0, 0f);
        }
    }

    public override void StartGame()
    {
        _pushTimer = 0f;
        _playerPushCount = 0;
        _computerPushCount = 0;
        _pushDiffer = 0;
        _MinAnimator = _player != null ? _player.GetComponent<Animator>() : null;
        _KongEAnimator = _Computer != null ? _Computer.GetComponent<Animator>() : null;

        if (_MinAnimator != null)
        {
            _MinAnimator.Play("Base Layer.Idle", 0, 0f);
        }
        if (_KongEAnimator != null)
        {
            _KongEAnimator.Play("Base Layer.Idle", 0, 0f);
        }
        _condition = EGameCondition.Playing;
    }

    public override void PlayingGame()
    {
        if (CPauseMenu.IsPaused)
            return;

        ComputerPush();
        PlayerPush();
        _pushDiffer = _playerPushCount - _computerPushCount;
    }

    public override void WinGame()
    {
        _condition = EGameCondition.Win;
      
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        _condition = EGameCondition.Loss;
  
        NotifyGameEnd(false);
    }

    private void HandleTimerUpdated(float remainingTime)
    {
        if(_condition != EGameCondition.Playing || remainingTime > 0f)
        {
            return;
        }

        if (_playerPushCount > _computerPushCount)
        {
            WinGame();
        }

        else 
            LossGame();


    }


}

