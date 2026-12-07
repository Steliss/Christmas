
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CGameFlowManager : MonoBehaviour
{
    //public event Action<MiniGameSO> OnMiniGameStarted;
    //public event Action<MiniGameResult> OnMiniGameEnded;

    #region Insfectors
    [SerializeField] private int _lifeCount = 3;
    [SerializeField] private Transform _minigamePos;

    #endregion

    #region Internal Variables

    private int _currentLife;
    private float _limitTIme;

    private bool _isPlaying;

    //private float MiniGameData _currentGameData;
    private IMiniGameFlow _gameFlow;

    #endregion


    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
