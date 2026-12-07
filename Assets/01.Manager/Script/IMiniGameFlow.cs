using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EGameResult
{
    Success,
    Fail

}

public struct SGmaeResult
{
    public string _gameId;
    public EGameResult _result;

    public SGmaeResult(string gameId, EGameResult result)
    {
        _gameId = gameId;
        _result = result;
    }

}


public interface IMiniGameFlow
{
    void Initialize();
    void StartGame();
    void StopGame();

}
