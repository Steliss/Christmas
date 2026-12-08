using UnityEngine;

[CreateAssetMenu(fileName = "CleanObject", menuName = "Christmas/MiniGame/2-2/CleanObject")]
public class CCleaningObjectSO : ScriptableObject
{
    [Header("물건")]
    [SerializeField] private Sprite _objectSprite;

    [Header("얼룩")]
    [SerializeField] private Texture2D _dirtTexture;

    [SerializeField] private Color _dirtColor = new Color(0.35f, 0.25f, 0.15f, 0.8f);

    [Tooltip("로컬 좌표 1유닛당 얼룩 무늬의 반복 횟수")]
    [Min(0.01f)]
    [SerializeField] private float _dirtTiling = 1f;

    public Sprite ObjectSprite => _objectSprite;
    public Texture2D DirtTexture => _dirtTexture;
    public Color DirtColor => _dirtColor;
    public float DirtTiling => _dirtTiling;
}
