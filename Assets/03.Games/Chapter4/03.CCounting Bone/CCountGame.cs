using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;
using Unity.Burst;
using UnityEngine.AI;
using MCPForUnity.External.Tommy;



public class CCountGame : CMiniGame
{
    #region 인스팩터
    [SerializeField] private const float _roundTime = 1.5f;
    [SerializeField, Range(6, 8)] private int _round = 6;
    
    [Header("player count")]
    [SerializeField] private int _pressCount;


    [Header("Bone count")]
    [SerializeField] private GameObject _bones;
    [SerializeField] private int _boneCount;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip _bonesAppearSound;
    [SerializeField] private AudioClip _countTapSound;
    [SerializeField] private AudioClip _correctRoundSound;
    [SerializeField] private AudioClip _incorrectRoundSound;
    #endregion

    #region 내부변수

    public event Action<float> OnRoundTimerUpdated;

    private CInputCommandHub _commandHub;
    private IInputCommand _spacePress;
    private CancellationTokenSource _cts;


    private int _victoryCount;
    private int _failCount;

    private float _roundEndTime;
    private bool _IsPress;

    #endregion


    private void Awake()
    {
        _spacePress = new CActionCommand(CountPress);


    }

    private void OnEnable()
    {
        _commandHub = FindAnyObjectByType<CInputCommandHub>();

        if (_commandHub == null)
        {
            Debug.LogWarning("[CCountGame] 씬에서 CInputCommandHub를 찾지 못함");
            return;
        }

        _commandHub.RegisterDown(EKeyAction.Space, _spacePress); 


    }

    private void OnDisable()
    {
        if (_commandHub != null)
        {
            _commandHub.UnregisterDown(EKeyAction.Space, _spacePress);
        }

        _condition = EGameCondition.None;
        StopRound();
    }

    private void Start()
    {
        StartGame();
    }

    private async UniTask RoundJudgement(CancellationToken cts)
    {
        int totalRound = Math.Clamp(_round, 6, 8);

        for(int i = 0; i < totalRound; i++)
        {
            bool isSuccess = await GameJudgement(cts);

            if(cts.IsCancellationRequested)
            {
                return;
            }

            AudioManager.Instance?.PlaySe(isSuccess ? _correctRoundSound : _incorrectRoundSound);
            if(isSuccess == true)
            {
                _victoryCount++;
                _currentValue = _victoryCount;
            }
            else
            {
                _failCount++;
            
            }

        }

        if (_failCount >= 2)
            LossGame();
        else
            WinGame();
        

    }

    private async UniTask<bool> GameJudgement(CancellationToken token)
    {
        _pressCount = 0;
        _boneCount = Random.Range(3, 9);
        ShowBones(_boneCount);
        AudioManager.Instance?.PlaySe(_bonesAppearSound);

        float remaining = _roundTime;
        _roundEndTime = Time.time + remaining;

        OnRoundTimerUpdated?.Invoke(remaining);

        while (remaining > 0f)
        {
            bool cancelled = await UniTask.NextFrame(cancellationToken: token).SuppressCancellationThrow();

            if(cancelled || token.IsCancellationRequested)
            {
                return false;
            }

            remaining = MathF.Max(0f, _roundEndTime - Time.time);
            OnRoundTimerUpdated?.Invoke(remaining);

        }

        return _pressCount == _boneCount;


    }

    private void ShowBones(int count)
    {
        Transform boneImages = _bones.transform;
        for (int i = 0; i < boneImages.childCount; i++)
        {
            boneImages.GetChild(i).gameObject.SetActive(i < count);
        }
    }

    private void CountPress()
    {
        if (_condition == EGameCondition.Playing && Time.time < _roundEndTime)
        {
            _pressCount++;
            AudioManager.Instance?.PlaySe(_countTapSound);
        }
    }

    public override void StartGame()
    {
        if (!isActiveAndEnabled || _condition == EGameCondition.Playing)
        {
            return;
        }

        _pressCount = 0;
        _boneCount = 0;
        _victoryCount = 0;
        _failCount = 0;
        _currentValue = 0;
        _condition = EGameCondition.Playing;

        if (_commandHub == null || !_commandHub.isActiveAndEnabled ||
            _bones == null || _bones.transform.childCount != 8)
        {
            Debug.LogError("[CCountGame] Check the input hub and the eight bone slots.", this);
            LossGame();
            return;
        }

        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Playing || _cts != null)
        {
            return;
        }

        _cts = new CancellationTokenSource();
        RoundJudgement(_cts.Token).Forget();
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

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

    private void StopRound()
    {
        _roundEndTime = 0f;

        CancellationTokenSource cancellation = _cts;
        _cts = null;

        cancellation?.Cancel();
        cancellation?.Dispose();

    }
}
