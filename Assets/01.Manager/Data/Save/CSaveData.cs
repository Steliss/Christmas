using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CSaveData
{
    #region 인스펙터
    [SerializeField] private bool _isPrologueCompleted;
    [SerializeField] private List<int> _clearedStageIDs = new List<int>();
    [SerializeField] private int _pendingStoryStageID = 0;
    [SerializeField] private List<CDecorationSaveData> _decorations = new List<CDecorationSaveData>();
    [SerializeField] private bool _isEndingCompleted;
    #endregion

    #region 프로퍼티
    public bool IsPrologueCompleted => _isPrologueCompleted;
    public List<int> ClearedStageIDs => _clearedStageIDs;
    public int PendingStoryStageID => _pendingStoryStageID;
    public List<CDecorationSaveData> Decorations => _decorations;
    public bool IsEndingCompleted => _isEndingCompleted;
    #endregion

    public void CompletePrologue()
    {
        _isPrologueCompleted = true;
    }

    public bool IsStageCleared(int stageID)
    {
        if (stageID <= 0)
        {
            return false;
        }

        for (int i = 0; i < _clearedStageIDs.Count; i++)
        {
            if (_clearedStageIDs[i] == stageID)
            {
                return true;
            }
        }

        return false;
    }

    public void AddClearedStage(int stageID)
    {
        if (stageID <= 0)
        {
            Debug.LogError("StageID는 1 이상이어야 합니다.");
            return;
        }

        if (IsStageCleared(stageID))
        {
            return;
        }

        _clearedStageIDs.Add(stageID);
    }

    public void SetPendingStoryStage(int stageID)
    {
        if (stageID <= 0)
        {
            Debug.LogError("StageID는 1 이상이어야 합니다.");
            return;
        }

        _pendingStoryStageID = stageID;
    }

    public void ClearPendingStoryStage()
    {
        _pendingStoryStageID = 0;
    }

    public void CompleteEnding()
    {
        _isEndingCompleted = true;
    }

    public CDecorationSaveData GetDecoration(string decorationID)
    {
        if (string.IsNullOrWhiteSpace(decorationID))
        {
            return null;
        }

        for (int i = 0; i < _decorations.Count; i++)
        {
            if (_decorations[i].DecorationID == decorationID)
            {
                return _decorations[i];
            }
        }

        return null;
    }

    public EDecorationState GetDecorationState(string decorationID)
    {
        CDecorationSaveData decoration = GetDecoration(decorationID);
        if (decoration == null)
        {
            return EDecorationState.NotAcquired;
        }

        return decoration.State;
    }

    public bool AcquireDecoration(string decorationID)
    {
        if (string.IsNullOrWhiteSpace(decorationID))
        {
            Debug.LogError("장식품 ID가 올바르지 않습니다.");
            return false;
        }

        CDecorationSaveData decoration = GetDecoration(decorationID);
        if (decoration != null)
        {
            return decoration.Acquire();
        }

        decoration = new CDecorationSaveData(decorationID);
        decoration.Acquire();
        _decorations.Add(decoration);
        return true;
    }

    public bool EquipDecoration(string decorationID)
    {
        if (string.IsNullOrWhiteSpace(decorationID))
        {
            Debug.LogError("장식품 ID가 올바르지 않습니다.");
            return false;
        }

        CDecorationSaveData decoration = GetDecoration(decorationID);
        if (decoration == null)
        {
            return false;
        }

        return decoration.Equip();
    }

    public int GetAcquiredDecorationCount()
    {
        int count = 0;
        for (int i = 0; i < _decorations.Count; i++)
        {
            EDecorationState state = _decorations[i].State;
            if (state == EDecorationState.Acquired || state == EDecorationState.Equipped)
            {
                count++;
            }
        }

        return count;
    }

    public int GetEquippedDecorationCount()
    {
        int count = 0;
        for (int i = 0; i < _decorations.Count; i++)
        {
            if (_decorations[i].State == EDecorationState.Equipped)
            {
                count++;
            }
        }

        return count;
    }
}
