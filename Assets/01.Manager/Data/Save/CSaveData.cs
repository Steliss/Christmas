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
}
