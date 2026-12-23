using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageDatabase", menuName = "Christmas/Data/Stage Database")]
public class StageDatabaseSO : ScriptableObject
{
    #region 인스펙터
    [SerializeField] private List<StageSO> _stages = new List<StageSO>();
    #endregion

    public int GetStageCount()
    {
        if (_stages == null)
        {
            return 0;
        }

        return _stages.Count;
    }

    public StageSO GetStageAt(int index)
    {
        return index >= 0 && index < GetStageCount() ? _stages[index] : null;
    }

    public StageSO GetFirstStage()
    {
        return GetStageCount() > 0 ? _stages[0] : null;
    }

    public StageSO GetStage(int stageID)
    {
        if (_stages == null)
        {
            return null;
        }

        for (int i = 0; i < _stages.Count; i++)
        {
            StageSO stage = _stages[i];
            if (stage != null && stage.StageID == stageID)
            {
                return stage;
            }
        }
        return null;
    }

    public bool ValidateData()
    {
        if (_stages == null || _stages.Count == 0)
        {
            Debug.LogError("StageDatabase가 비어 있습니다.");
            return false;
        }

        List<MiniGameSO> checkedMiniGames = new List<MiniGameSO>();
        for (int i = 0; i < _stages.Count; i++)
        {
            StageSO stage = _stages[i];
            if (stage == null)
            {
                Debug.LogError("StageSO 참조가 없습니다.");
                return false;
            }

            if (stage.StageID <= 0)
            {
                Debug.LogError("StageID가 올바르지 않습니다.");
                return false;
            }

            for (int j = 0; j < i; j++)
            {
                if (_stages[j].StageID == stage.StageID)
                {
                    Debug.LogError("StageID가 중복되었습니다.");
                    return false;
                }
            }

            int miniGameCount = stage.GetMiniGameCount();
            if (miniGameCount == 0)
            {
                Debug.LogError("미니게임 목록이 비어 있습니다.");
                return false;
            }

            for (int index = 0; index < miniGameCount; index++)
            {
                MiniGameSO miniGame = stage.GetMiniGame(index);
                if (miniGame == null)
                {
                    Debug.LogError("MiniGameSO 참조가 없습니다.");
                    return false;
                }

                if (!miniGame.ValidateData())
                {
                    return false;
                }

                bool isChecked = false;
                for (int j = 0; j < checkedMiniGames.Count; j++)
                {
                    if (checkedMiniGames[j] == miniGame)
                    {
                        isChecked = true;
                        break;
                    }

                    if (checkedMiniGames[j].MiniGameID == miniGame.MiniGameID)
                    {
                        Debug.LogError("MiniGameID가 중복되었습니다.");
                        return false;
                    }
                }

                if (!isChecked)
                {
                    checkedMiniGames.Add(miniGame);
                }
            }
        }
        return true;
    }
}
