using UnityEngine;

public class DataManager : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private StageDatabaseSO _stageDatabase;
    #endregion

    #region 내부 변수
    private bool _isInitialized;
    #endregion

    #region 프로퍼티
    public bool IsInitialized => _isInitialized;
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
}

