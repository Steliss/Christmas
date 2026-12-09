using UnityEngine;

public class CManagerDontDestroy : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private DataManager _dataManager;
    #endregion

    #region 내부 변수
    private static CManagerDontDestroy _instance;
    private bool _isReady;
    private bool _hasFailed;
    #endregion

    #region 프로퍼티
    public static CManagerDontDestroy Instance => _instance;
    public bool IsReady => CheckReady();
    public bool HasFailed => _hasFailed;
    #endregion

    private bool CheckReady()
    {
        if (!_isReady)
        {
            return false;
        }

        if (_dataManager == null)
        {
            return false;
        }

        if (!_dataManager.IsInitialized)
        {
            return false;
        }

        return true;
    }

    private void Awake()
    {
        if (transform.parent != null)
        {
            _hasFailed = true;
            Debug.LogError("공통 매니저는 루트 오브젝트에 배치해야 합니다.");
            return;
        }

        if (_instance != null && _instance != this)
        {
            if (!_instance._hasFailed)
            {
                Destroy(gameObject);
                return;
            }

            Destroy(_instance.gameObject);
        }

        _instance = this;

        DontDestroyOnLoad(gameObject);
        _hasFailed = true;

        _isReady = InitializeManagers();
        _hasFailed = !_isReady;
    }

    private bool InitializeManagers()
    {
        if (_dataManager == null)
        {
            Debug.LogError("DataManager 참조가 없습니다.");
            return false;
        }

        if (_dataManager.transform != transform && !_dataManager.transform.IsChildOf(transform))
        {
            Debug.LogError("DataManager는 공통 루트 또는 자식에 배치해야 합니다.");
            return false;
        }

        return _dataManager.Initialize();
    }

    public static DataManager GetDataManager()
    {
        if (_instance == null)
        {
            Debug.LogError("공통 매니저가 없습니다.");
            return null;
        }

        if (!_instance.IsReady)
        {
            Debug.LogError("DataManager가 준비되지 않았습니다.");
            return null;
        }

        return _instance._dataManager;
    }

    private void OnDestroy()
    {
        if (_instance != this)
        {
            return;
        }

        _isReady = false;
        _hasFailed = true;
        _instance = null;
    }
}
