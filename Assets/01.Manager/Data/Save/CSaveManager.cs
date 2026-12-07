using System;
using System.IO;
using UnityEngine;

public static class CSaveManager
{
    #region 프로퍼티
    private static string GamePath => Path.Combine(Application.persistentDataPath, "Game_1.json");
    private static string SettingsPath => Path.Combine(Application.persistentDataPath, "Settings.json");
    #endregion

    public static bool HasGameSave()
    {
        return File.Exists(GamePath);
    }

    public static bool HasSettingsSave()
    {
        return File.Exists(SettingsPath);
    }

    public static bool SaveGame(CSaveData data)
    {
        return SaveJson(data, GamePath);
    }

    public static CSaveData LoadGame()
    {
        return LoadGameFromPath(GamePath);
    }

    public static bool SaveSettings(CSettingsData data)
    {
        return SaveJson(data, SettingsPath);
    }

    public static CSettingsData LoadSettings()
    {
        return LoadSettingsFromPath(SettingsPath);
    }

    private static bool SaveJson(object data, string path)
    {
        if (data == null)
        {
            Debug.LogError("저장할 데이터가 없습니다.");
            return false;
        }

        string json;
        try
        {
            json = JsonUtility.ToJson(data);
        }
        catch (Exception)
        {
            Debug.LogError("저장 데이터를 JSON으로 변환하지 못했습니다.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            Debug.LogError("변환한 저장 JSON이 비어 있습니다.");
            return false;
        }

        try
        {
            File.WriteAllText(path, json);
        }
        catch (Exception)
        {
            Debug.LogError("저장 파일을 쓰지 못했습니다.");
            return false;
        }

        return true;
    }

    private static CSaveData LoadGameFromPath(string path)
    {
        string json = ReadJson(path);
        if (json == null)
        {
            return null;
        }

        CSaveData data;
        try
        {
            data = JsonUtility.FromJson<CSaveData>(json);
        }
        catch (Exception)
        {
            Debug.LogError("게임 저장 JSON을 읽을 수 없습니다.");
            return null;
        }

        if (data == null)
        {
            Debug.LogError("게임 저장 데이터가 없습니다.");
        }

        return data;
    }

    private static CSettingsData LoadSettingsFromPath(string path)
    {
        string json = ReadJson(path);
        if (json == null)
        {
            return null;
        }

        CSettingsData data;
        try
        {
            data = JsonUtility.FromJson<CSettingsData>(json);
        }
        catch (Exception)
        {
            Debug.LogError("환경 설정 JSON을 읽을 수 없습니다.");
            return null;
        }

        if (data == null)
        {
            Debug.LogError("환경 설정 데이터가 없습니다.");
        }

        return data;
    }

    private static string ReadJson(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception)
        {
            Debug.LogError("저장 파일을 읽지 못했습니다.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            Debug.LogError("저장 파일이 비어 있습니다.");
            return null;
        }

        return json;
    }
}
