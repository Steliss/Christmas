using System;
using System.IO;
using UnityEngine;

public static class CSaveManager
{
    #region 내부 변수
    private static string _saveDirectory = Application.persistentDataPath;
    #endregion

    #region 프로퍼티
    private static string SettingsPath => Path.Combine(_saveDirectory, "Settings.json");
    #endregion

    public static string GetGamePath(int slot)
    {
        if (slot < 1 || slot > 3)
        {
            Debug.LogError("저장 슬롯은 1부터 3까지 사용할 수 있습니다.");
            return null;
        }

        return Path.Combine(_saveDirectory, "Game_" + slot + ".json");
    }

    public static bool HasGameSave(int slot)
    {
        string path = GetGamePath(slot);
        if (path == null)
        {
            return false;
        }

        return File.Exists(path);
    }

    public static bool HasSettingsSave()
    {
        return File.Exists(SettingsPath);
    }

    public static bool SaveGame(CSaveData data, int slot)
    {
        string path = GetGamePath(slot);
        if (path == null)
        {
            return false;
        }

        return SaveJson(data, path);
    }

    public static CSaveData LoadGame(int slot)
    {
        string path = GetGamePath(slot);
        if (path == null)
        {
            return null;
        }

        return LoadGameFromPath(path);
    }

    public static bool DeleteGameSave(int slot)
    {
        string path = GetGamePath(slot);
        if (path == null || !File.Exists(path))
        {
            return false;
        }

        try
        {
            File.Delete(path);
        }
        catch (Exception)
        {
            Debug.LogError("게임 저장 파일을 삭제하지 못했습니다.");
            return false;
        }

        return true;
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
