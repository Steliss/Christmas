using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stage", menuName = "Christmas/Data/Stage")]
public class StageSO : ScriptableObject
{
    #region 인스펙터
    [SerializeField] private int _stageID;
    [SerializeField] private string _stageName;
    [SerializeField] private string _sceneInfo;
    [SerializeField] private List<MiniGameSO> _miniGames = new List<MiniGameSO>();
    #endregion

    #region 프로퍼티
    public int StageID => _stageID;
    public string StageName => _stageName;
    public string SceneInfo => _sceneInfo;
	#endregion

    public int GetMiniGameCount()
    {
        if (_miniGames == null)
        {
            return 0;
        }

        return _miniGames.Count;
    }

    public MiniGameSO GetMiniGame(int index)
    {
        if (_miniGames == null || index < 0 || index >= _miniGames.Count)
        {
            return null;
        }

        return _miniGames[index];
    }
}
