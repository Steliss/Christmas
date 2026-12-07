using System;
using UnityEngine;

public enum EDecorationState
{
    NotAcquired,
    Acquired,
    Equipped
}

[Serializable]
public class CDecorationSaveData
{
    #region 인스펙터
    [SerializeField] private string _decorationID = string.Empty;
    [SerializeField] private EDecorationState _state = EDecorationState.NotAcquired;
    #endregion

    #region 프로퍼티
    public string DecorationID => _decorationID;
    public EDecorationState State => _state;
    #endregion

    public CDecorationSaveData(string decorationID)
    {
        _decorationID = decorationID;
    }

    public bool Acquire()
    {
        if (_state != EDecorationState.NotAcquired)
        {
            return false;
        }

        _state = EDecorationState.Acquired;
        return true;
    }

    public bool Equip()
    {
        if (_state != EDecorationState.Acquired)
        {
            return false;
        }

        _state = EDecorationState.Equipped;
        return true;
    }
}
