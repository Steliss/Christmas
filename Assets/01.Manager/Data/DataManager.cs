using UnityEngine;

public class DataManager : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private StageDatabaseSO _stageDatabase;
    #endregion

    #region 내부 변수
    private bool _isInitialized;
    private int _currentSlot = 0;
    private CSaveData _currentSaveData;
    #endregion

    #region 프로퍼티
    public bool IsInitialized => _isInitialized;
    public int CurrentSlot => _currentSlot;
    public CSaveData CurrentSaveData => _currentSaveData;
    #endregion

    public bool Initialize()
    {
        _isInitialized = false;
        if (_stageDatabase == null)
        {
            Debug.LogError("StageDatabase가 연결되지 않았습니다.");
            return false;
        }

        if (!_stageDatabase.ValidateData())
        {
            return false;
        }

        _isInitialized = true;
        return true;
    }

    public StageSO GetStage(int stageID)
    {
        if (!_isInitialized || _stageDatabase == null)
        {
            return null;
        }

        return _stageDatabase.GetStage(stageID);
    }

    public bool NewGame(int slot)
    {
        if (slot < 1 || slot > 3)
        {
            Debug.LogError("저장 슬롯은 1부터 3까지 사용할 수 있습니다.");
            return false;
        }

        if (CSaveManager.HasGameSave(slot))
        {
            return false;
        }

        _currentSaveData = new CSaveData();
        _currentSlot = slot;
        return true;
    }

    public bool LoadGame(int slot)
    {
        CSaveData data = CSaveManager.LoadGame(slot);
        if (data == null)
        {
            return false;
        }

        _currentSaveData = data;
        _currentSlot = slot;
        return true;
    }

    public bool SaveGame()
    {
        if (_currentSaveData == null)
        {
            return false;
        }

        return CSaveManager.SaveGame(_currentSaveData, _currentSlot);
    }

    public void ClearCurrentSaveData()
    {
        _currentSlot = 0;
        _currentSaveData = null;
    }
}

