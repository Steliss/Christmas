using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Random = UnityEngine.Random;
using Unity.Burst;
using UnityEngine.AI;
using MCPForUnity.External.Tommy;
using Unity.VisualScripting.Antlr3.Runtime;
using System.Threading.Tasks;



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
            Debug.LogWarning("[CSwimming] 씬에서 CInputCommandHub를 찾지 못함");
            return;
        }

        _commandHub.RegisterDown(EKeyAction.Space, _spacePress); 


    }

    private void OnDisable()
    {
        if(_commandHub != null)
        {
            return;
        }

        _commandHub.UnregisterDown(EKeyAction.Space, _spacePress);
    }

    void Start()
    {

    }


    void Update()
    {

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

    private async Task<bool> GameJudgement(CancellationToken token)
    {
        _pressCount = 0;
        _boneCount = Random.Range(3, 9);

        Transform boneImages = _bones.transform;

        for(int i = 0; i < _boneCount; i++)
        {
            _bones.transform.position += _bones.transform.right * i;

            boneImages.GetChild(i).gameObject.SetActive(i < _boneCount);
            
        }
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

    private void CountPress()
    {
        if(_condition == EGameCondition.Playing)
        {
            _pressCount++;
        }


    }


    public override void StartGame()
    {
        if(_commandHub == null || !_commandHub.isActiveAndEnabled)
        {
            Debug.LogError("[CCountGame] 인스팩터를 확인해주세요");
           
            return;
        }
        
        
        _pressCount = 0;
        _boneCount = 0;
        _victoryCount = 0;
        _failCount = 0;
        _currentValue = 0;
        _condition = EGameCondition.Playing;

        if(_commandHub == null || _bones == null)
        {
            Debug.LogWarning("[CCountGame] 입력 허브와 Bones 아래의 뼈 이미지 7개를 확인해주세요.");

            return;
        }

        PlayingGame();

    }

    public override void PlayingGame()
    {
        if(_condition != EGameCondition.Playing || _cts != null)
        {
            Debug.Log("[CCountGame] 게임이 플레이 중이 아닙니다.");
            return;
        }

        _cts = new CancellationTokenSource();
        RoundJudgement(_cts.Token).Forget();


        for(int i = 0; i < _round; i++)
        {
            _boneCount = Random.Range(2, 8);


            float Timer = 0f;

            while (_roundTime >= Timer)
            {
                if (Keyboard.current?.spaceKey.wasPressedThisFrame == true)
                {
                    _pressCount++;
                }

                Timer += Time.deltaTime;



            }

            Timer = 0f;

            
            if (_boneCount == _pressCount)
            {

                return;
            }

            else
            {
                LossGame();
                return;
            }



        }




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
