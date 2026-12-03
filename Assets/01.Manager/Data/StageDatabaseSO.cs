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
            return false;
        }

        List<MiniGameSO> checkedMiniGames = new List<MiniGameSO>();
        for (int i = 0; i < _stages.Count; i++)
        {
            StageSO stage = _stages[i];
            if (stage == null || stage.StageID <= 0)
            {
                return false;
            }

            for (int j = 0; j < i; j++)
            {
                if (_stages[j].StageID == stage.StageID)
                {
                    return false;
                }
            }

            int miniGameCount = stage.GetMiniGameCount();
            if (miniGameCount == 0)
            {
                return false;
            }

            for (int index = 0; index < miniGameCount; index++)
            {
                MiniGameSO miniGame = stage.GetMiniGame(index);
                if (miniGame == null || !miniGame.ValidateData())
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
