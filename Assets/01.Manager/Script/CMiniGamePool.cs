using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CMiniGamePool : MonoBehaviour
{
    [SerializeField] private Transform _pool;

    private readonly Dictionary<string, GameObject> _spawnToId = new Dictionary<string, GameObject>();


    private readonly List<GameObject> _spawnGames = new List<GameObject>();

    /// <summary>
    /// 선택한 장(StageSO)에 포함된 미니게임 프리팹들을 미리 생성해 두는 함수
    /// </summary>
    public void PrewarmGame(StageSO stage)
    {
        ClearPool();

        if (stage == null)
        {
            Debug.LogWarning("[CMiniGamePool] StageSO을 찾을 수 없습니다.");
            return;
        }

        if (_pool == null)
        {
            Debug.LogWarning("[CMiniGamePool] _pool Transform을 찾을 수 없습니다.");
            return;
        }


        int count = stage.GetMiniGameCount();
        for(int i = 0; i < count; i++)
        {
            MiniGameSO mgData = stage.GetMiniGame(i);
            if(mgData == null || mgData.Prefab == null)
            {
                Debug.LogWarning($"{mgData.name} or {mgData.Prefab}이 존재 하지 않습니다.");
                continue;
            }

            if (_spawnToId.ContainsKey(mgData.MiniGameID)) continue;

            GameObject go = Instantiate(mgData.Prefab, _pool);
            go.name = mgData.MiniGameID;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.SetActive(false);

            _spawnToId.Add(mgData.MiniGameID, go);
            _spawnGames.Add(go);

        }
    }

    public GameObject GetGame(string miniGameID)
    {
        if(string.IsNullOrEmpty(miniGameID))
        {
            Debug.LogError("미니게임 ID가 null입니다.");
            return null;
        }

        if(_spawnToId.TryGetValue(miniGameID, out GameObject instance) && instance != null)
        {
            instance.transform.SetParent(_pool,false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.SetActive(true);
            return instance;
        }

        Debug.LogError($"미니게임 ID {miniGameID}에 해당하는 미니게임이 존재하지 않습니다.");
        return null;

    }

    public void ReturnToPool(GameObject go)
    {
        if (go == null) return;

        go.SetActive(false);
        if(_pool != null && go.transform.parent != _pool)
        {
            go.transform.SetParent(_pool,false);
        }
        go.transform.localPosition= Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
                       

    }

    public void ClearPool()
    {
        for(int i = 0; i < _spawnGames.Count; i++)
        {
            GameObject go = _spawnGames[i];
            if(go != null)
            {
                Destroy(go);
            }

        }

        _spawnGames.Clear();
        _spawnToId.Clear();
    }



}
