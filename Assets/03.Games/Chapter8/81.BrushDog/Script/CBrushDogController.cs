using System.Collections.Generic;
using UnityEngine;

public class CBrushDogController : CMiniGame
{
    [SerializeField] private CBrushDogTool _tool;
    [SerializeField] private Transform _furRoot;

    private readonly List<CBrushDogPiece> _roundPieces = new List<CBrushDogPiece>();

    private void OnDisable()
    {
        if (_condition == EGameCondition.Ready || _condition == EGameCondition.Playing)
        {
            _condition = EGameCondition.None;
        }

        _tool.SetCanDrag(false);
        UnsubscribeFromPieces();
    }


    public override void StartGame()
    {
        _condition = EGameCondition.Ready;

        _currentValue = 0f;
        _tool.SetCanDrag(false);

        if (_tool == null || _furRoot == null)
        {
            Debug.LogError("인스펙터 연결 확인.", this);
            return;
        }

        foreach (CBrushDogPiece piece in _furRoot.GetComponentsInChildren<CBrushDogPiece>())
        {
            if (!piece.isActiveAndEnabled)
            {
                continue;
            }

            piece.ResetPiece();
            piece.OnLanded += HandleFurLanded;
            _roundPieces.Add(piece);
        }

        PlayingGame();
    }

    public override void PlayingGame()
    {
        _condition = EGameCondition.Playing;
        _tool.SetCanDrag(true);
    }

    // 땅에 떨어졌을때
    private void HandleFurLanded()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _currentValue++;

        if (_currentValue >= _targetValue)
        {
            WinGame();
        }
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _tool.SetCanDrag(false);
        UnsubscribeFromPieces();
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _tool.SetCanDrag(false);
        UnsubscribeFromPieces();
        NotifyGameEnd(false);
    }

    // 조각들에 대한 구독 초기화 
    private void UnsubscribeFromPieces()
    {
        foreach (CBrushDogPiece piece in _roundPieces)
        {
            if (piece != null)
            {
                piece.OnLanded -= HandleFurLanded;
            }
        }

        _roundPieces.Clear();
    }
}
