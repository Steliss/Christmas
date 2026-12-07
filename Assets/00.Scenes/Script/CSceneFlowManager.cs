using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum ESceneState
{
    Title = 0,
    PlayGame = 1,
    TopView = 2,
    Result = 10
}

public class SceneEntry
{
    public ESceneState Id;
    public string SceneName;
}

public class CSceneFlowManager : MonoBehaviour , ISceneFlow
{

    #region Inspector
    [Header("씬 정보")]
    [SerializeField] private ESceneState _state = ESceneState.Title;
    [SerializeField] private List<SceneEntry> _scenes = new List<SceneEntry>();

    [Header("Scene Fade info")]
    [SerializeField] private CanvasGroup _fadeGruop;
    [SerializeField] private float _fadeDuration = 1.0f;

    // 로딩 씬에 필요한 부분 있으면 하단의 인스팩터에 추가 하면됨
    [Header("Loading")]
    [SerializeField] private TMP_Text _loadingText;
     
    #endregion


    #region 내부변수
    private static CSceneFlowManager _instance;


    public IReadOnlyList<SceneEntry> Entries => _scenes;

    public event Action SceneChanged;

    #endregion

    private void Awake()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(this.gameObject);


    }


    void Start()
    {
        
    }


    void Update()
    {
        
    }

  
    private void LoadScene()
    {
        switch (_state)
        {
            case ESceneState.Title:
                _state = ESceneState.Title;

                break;
            case ESceneState.PlayGame:
                break;
            case ESceneState.TopView:
                break;
            case ESceneState.Result:
                break;
            
        }

    }

    private void TransitionScene()
    {
        if(_fadeGruop == null)
        {
            return;
        }

        _fadeGruop.alpha = 0.0f;
        _fadeGruop.blocksRaycasts = false;
        _fadeGruop.interactable = false;
    }




    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

}
