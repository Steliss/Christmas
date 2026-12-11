using System;
using UnityEngine;

[Serializable]
public class CSettingsData
{
    #region 인스펙터
    [SerializeField] private float _masterVolume = 1.0f;
    [SerializeField] private float _bgmVolume = 1.0f;
    [SerializeField] private float _sfxVolume = 1.0f;
    #endregion

    #region 프로퍼티
    public float MasterVolume => _masterVolume;
    public float BGMVolume => _bgmVolume;
    public float SFXVolume => _sfxVolume;
    #endregion
}
