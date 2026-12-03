using UnityEngine;

[CreateAssetMenu(fileName = "MiniGame", menuName = "Christmas/Data/Mini Game")]
public class MiniGameSO : ScriptableObject
{
    #region 인스펙터
    [SerializeField] private string _miniGameID;
    [SerializeField] private string _miniGameName;
    [SerializeField] private float _timeLimit;
    [SerializeField] private string _controlGuide;
    [SerializeField] private string _rulesDescription;
    [SerializeField] private GameObject _prefab;
    #endregion

    #region 프로퍼티
    public string MiniGameID => _miniGameID;
    public string MiniGameName => _miniGameName;
    public float TimeLimit => _timeLimit;
    public string ControlGuide => _controlGuide;
    public string RulesDescription => _rulesDescription;
    public GameObject Prefab => _prefab;
    #endregion

    public bool ValidateData()
    {
        if (string.IsNullOrWhiteSpace(_miniGameID) || _prefab == null)
        {
            return false;
        }

        if (_timeLimit < 0.0f)
        {
            return false;
        }

        return true;
    }
}
