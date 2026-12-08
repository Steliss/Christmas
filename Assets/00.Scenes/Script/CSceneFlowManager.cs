using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


public enum ESceneState
{
    Title = 0,
    PlayGame = 1,
    GameChoice = 2,
    Result = 10
}



public class CSceneFlowManager : MonoBehaviour
{

    public static CSceneFlowManager Instance { get; private set; }

    [Header("¾À Á¤º¸")]
    [SerializeField] private string _title;
    [SerializeField] private string _playGame;
    [SerializeField] private string _gameChoice;
    [SerializeField] private string _result;



    public ESceneState CurrentState { get; private set; } = ESceneState.Title;


    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
   
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    private void LoadTitle()
    {
        CurrentState = ESceneState.Title;
        SceneManager.LoadScene(_title);

    }

    private void LoadPlayerGame()
    {
        CurrentState = ESceneState.PlayGame;
        SceneManager.LoadScene(_playGame);
    }

    private void LoadChoice()
    {
        CurrentState = ESceneState.GameChoice;
        SceneManager.LoadScene(_gameChoice);
    }

    private void LoadResult()
    {
        CurrentState = ESceneState.Result;
        SceneManager.LoadScene(_result);
    }


}

