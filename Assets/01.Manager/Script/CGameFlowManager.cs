
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class CGameFlowManager : MonoBehaviour
{
    #region Inspectors
    [Header("data & pull")]
    [SerializeField] private StageDatabaseSO _stageDB;
    [SerializeField] private CMiniGamePool _mgPool;

    [Header("Setting")]
    [SerializeField, Min(0), Tooltip("0이면 StageDatabase의 첫 번째 장부터 시작합니다.")] private int _startStageID;
    [SerializeField] private int _lifeCount = 3;
    [SerializeField] private Transform _minigamePos;

    [Header("Result Window")]
    [SerializeField] private CGameResult _gameResult;

    #endregion

    #region Event Func
    public event Action<StageSO> OnStageStarted;
    public event Action<StageSO> OnStageEnded;
    public event Action<MiniGameSO> OnMiniGameStarted;
    public event Action<MiniGameSO, bool> OnMiniGameEnded;
    public event Action<float> OnTimerUpdated;
    public event Action<int, int> OnLifeChanged;
    public event Action OnGameOver;

    #endregion


    #region Internal Variables
    private StageSO _currentStage;
    private MiniGameSO _currentData;
    private GameObject _currentGO;
    private CMiniGame _currentGame;

    private int _currentGameIndex;
    private int _currentLives;
    private float _remainingTime;
    private bool _isPlaying;
    private bool _isGameOver;

    private readonly CancellationTokenSource _resultCts = new CancellationTokenSource();
    #endregion


    private void OnDestroy()
    {
        Unsubscribe(_currentGame);
        _resultCts.Cancel();
        _resultCts.Dispose();

    }
    void Start()
    {
        if(_stageDB == null || !_stageDB.ValidateData())
        {
            Debug.LogError("[CGameFlowManager] StageDB가 존재하지 않거나, 데이터가 없습니다.");
            return;
        }

        if(_mgPool == null)
        {
            Debug.LogError("[CGameFlowManager] _mgPool이 존재하지 않거나, 데이터가 없습니다.");
            return;
        }


        _currentLives = _lifeCount;
        OnLifeChanged?.Invoke(_currentLives, _lifeCount);

        int stageID = CFreeModeSession.IsActive ? CFreeModeSession.StageID : _startStageID;
        StageSO startStage = stageID > 0
            ? _stageDB.GetStage(stageID)
            : _stageDB.GetFirstStage();
        if (startStage == null)
        {
            Debug.LogError("[CGameFlowManager] 시작할 StageSO가 존재하지 않습니다.");
            return;
        }

        StartStage(startStage.StageID);
    }


    void Update()
    {
        if (CPauseMenu.IsPaused)
            return;

        if (_isPlaying == false || _currentData == null || _currentGame == null) return;
        if (_currentGame is CCountGame) return;

        if(_currentGame.GameTime > 0f)
        {
            _remainingTime -= Time.deltaTime;
            if(_remainingTime  < 0f)
            {
                _remainingTime = 0f;
            }

            OnTimerUpdated?.Invoke(_remainingTime);

            if(_remainingTime <= 0f && _isGameOver == false)
            {
                _isGameOver = true;
                ReportResult(false, true).Forget();
            }
        }
        


        
    }

    public void StartStage(int stageID)
    {
        _currentStage = _stageDB.GetStage(stageID);
        if(_currentStage == null)
        {
            Debug.LogError($"[CGameFlowManager]StageID {stageID}에 해당하는 StageSO가 존재하지 않습니다.");
            return;
        }

        _currentGameIndex = 0;
        _mgPool.PrewarmGame(_currentStage);

        OnStageStarted?.Invoke(_currentStage);
        LoadNextStage();
    }

    private void LoadNextStage()
    {
        if(_currentGO != null && _mgPool != null)
        {
            // 현재 미니게임 진행 중이니까 다시 풀에 넣자.
            Unsubscribe(_currentGame);
            _currentGame = null;
            _mgPool.ReturnToPool(_currentGO);
            _currentGO = null;
           
            Debug.Log("[CGameFlowManager] 현재 미니게임이 진행 중이어서 풀에 다시 집어 넣습니다.");
        }

        if (_currentStage == null) return;

        // 현재 장의 미니게임을 완료 함.
        if (_currentGameIndex >= _currentStage.GetMiniGameCount())
        {
            Debug.Log($"[CGameFlowManager] StageID {_currentStage.StageID}의 모든 미니게임을 완료했습니다.");
            _isPlaying = false;
            OnStageEnded?.Invoke(_currentStage);
            if (CFreeModeSession.IsActive)
                CFreeModeSession.OpenMenu();
            return;
        }

        _currentData = _currentStage.GetMiniGame(_currentGameIndex);
        if(_currentData == null || !_currentData.ValidateData())
        {
            Debug.LogWarning($"[CGameFlowManager] StageID {_currentStage.StageID}의 미니게임 인덱스 {_currentGameIndex}에 해당하는 MiniGameSO가 존재하지 않거나, 데이터가 없습니다.");
            return;
        }

        _currentGO = _mgPool.GetGame(_currentData.MiniGameID);
        if (_currentGO == null) return;

        _currentGame = _currentGO.GetComponentInChildren<CMiniGame>();
        if(_currentGame == null)
        {
            Debug.LogWarning($"[CGameFlowManager] 미니게임 {_currentData.name}에 CMiniGame이 존재하지 않습니다.");
            return;
        }

        if(_minigamePos != null)
        {
            _currentGO.transform.position = _minigamePos.position;
        }

        
        _isGameOver = false;
        _isPlaying = true;

        if (_currentGame is CCountGame)
        {
            _remainingTime = 0f;
        }
        else
        {
            _remainingTime = _currentGame.GameTime;
            OnTimerUpdated?.Invoke(_remainingTime);
        }
        
        // 미니게임 시작
        Subscribe(_currentGame);
        OnMiniGameStarted?.Invoke(_currentData);

        _currentGame.StartGame();

    }

    private async UniTask ReportResult(bool isSuccess, bool timeOut = false)
    {
        if (_isPlaying == false) return;
        _isPlaying = false;

        if(timeOut)
        {
            _currentGame.LossGame();
        }


        OnMiniGameEnded?.Invoke(_currentData, isSuccess);

        if(isSuccess == false)
        {
            _currentLives--;
            OnLifeChanged?.Invoke(_currentLives, _lifeCount);
                 
        }

        bool noLives = !isSuccess && _currentLives <= 0;

        CancellationToken token = _resultCts.Token;
        await _gameResult.ShowResult(isSuccess, timeOut, token, noLives);

        if (token.IsCancellationRequested) return;


       if (noLives)
        {
            if (_currentGO != null && _mgPool != null)
            {
                Unsubscribe(_currentGame);
                _mgPool.ReturnToPool(_currentGO);
                _currentGO = null;
                _currentGame = null;
            }

            OnGameOver?.Invoke();

            _currentLives = _lifeCount;
            OnLifeChanged?.Invoke(_currentLives,_lifeCount);

            StartStage(_currentStage.StageID);
            return;
        }

        if(isSuccess == true)
        {
            _currentGameIndex++;

        }
        LoadNextStage();


    }




    private void Subscribe(CMiniGame game)
    {
        if (game == null) return;

        game.OnGameEnd -= HandleMiniGameEnd;
        game.OnGameEnd += HandleMiniGameEnd;

        if (game is CCountGame countGame)
        {
            countGame.OnRoundTimerUpdated -= HandleRoundTimerUpdated;
            countGame.OnRoundTimerUpdated += HandleRoundTimerUpdated;
        }
    }

    private void Unsubscribe(CMiniGame game)
    {
        if (game == null) return;

        game.OnGameEnd -= HandleMiniGameEnd;

        if (game is CCountGame countGame)
        {
            countGame.OnRoundTimerUpdated -= HandleRoundTimerUpdated;
        }
    }

    private void HandleRoundTimerUpdated(float remaining)
    {
        if (!_isPlaying || !(_currentGame is CCountGame))
        {
            return;
        }

        _remainingTime = remaining;
        OnTimerUpdated?.Invoke(_remainingTime);
    }



    private void HandleMiniGameEnd(bool isWin)
    {
        ReportResult(isWin).Forget();
    }

}
