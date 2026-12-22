using UnityEngine;

public class CDirtySurface : CCleanSurface
{
    // 기존 그릇 프리팹에 저장된 렌더러 참조를 가져오는 데 사용한다.
    [SerializeField, HideInInspector] private SpriteRenderer _objectRend;

    [Header("얼룩 렌더러")]
    [SerializeField] private SpriteRenderer _dirtRend;

    private static readonly int ObjectTexID = Shader.PropertyToID("_ObjectTex");
    private static readonly int DirtTexID = Shader.PropertyToID("_DirtTex");
    private static readonly int DirtColorID = Shader.PropertyToID("_DirtColor");
    private static readonly int DirtTilingID = Shader.PropertyToID("_DirtTiling");
    private static readonly int CleanMaskID = Shader.PropertyToID("_CleanMask");
    private static readonly int LocalRectID = Shader.PropertyToID("_LocalRect");
    private static readonly int DirtOffsetID = Shader.PropertyToID("_DirtOffset");

    private CCleaningObjectSO _objectData;
    private Texture2D _cleanMask;
    private Color32[] _maskPixels;
    private MaterialPropertyBlock _propertyBlock;
    private bool _maskChanged;

    protected override float CalculateProgress(float current, float amount) => 1f;

    public float CleanProgress => Progress;


    private void OnDestroy()
    {
        if (_cleanMask != null)
        {
            Destroy(_cleanMask);
        }
    }


    public void Initialize(CCleaningObjectSO objectData)
    {
        _objectData = objectData;

        if (_targetRenderer == null)
        {
            _targetRenderer = _objectRend;
        }

        if (_targetRenderer != null)
        {
            _targetRenderer.drawMode = SpriteDrawMode.Simple;
        }

        base.Initialize();
    }


    public void Clean(Vector2 previousWorldPosition, Vector2 currentWorldPosition, float radius)
    {
        base.Clean(previousWorldPosition, currentWorldPosition, radius, 1f);
    }

    protected override Sprite OnInitialize()
    {
        if (_objectData == null || _objectData.ObjectSprite == null)
        {
            Debug.LogWarning("청소할 물건의 스프라이트가 없습니다.", this);
            return null;
        }

        if (_dirtRend == null || _dirtRend == _targetRenderer)
        {
            Debug.LogWarning("물건과 별도의 얼룩 렌더러를 지정해 주세요.", this);
            return null;
        }

        Texture2D dirtTexture = _objectData.DirtTexture;
        if (dirtTexture != null && !dirtTexture.isReadable)
        {
            Debug.LogError("얼룩 텍스처의 Read/Write를 활성화해 주세요.", this);
            return null;
        }

        return _objectData.ObjectSprite;
    }

    protected override float CalculateWeight(float objectAlpha, Vector2 uv)
    {
        Texture2D dirtTexture = _objectData.DirtTexture;
        float dirtAlpha = 1f;

        if (dirtTexture != null)
        {
            Bounds bounds = InitialBounds;
            float localX = bounds.min.x + uv.x * bounds.size.x;
            float localY = bounds.min.y + uv.y * bounds.size.y;
            float tiling = _objectData.DirtTiling;
            dirtAlpha = dirtTexture.GetPixelBilinear(localX * tiling, localY * tiling).a;
        }

        return objectAlpha * dirtAlpha * _objectData.DirtColor.a;
    }

    protected override void OnResetVisual(int resolution)
    {
        if (_cleanMask == null || _cleanMask.width != resolution)
        {
            if (_cleanMask != null)
            {
                Destroy(_cleanMask);
            }

            _cleanMask = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
            _cleanMask.wrapMode = TextureWrapMode.Clamp;
            _cleanMask.filterMode = FilterMode.Bilinear;
            _maskPixels = new Color32[resolution * resolution];
        }

        Color32 dirty = new Color32(255, 255, 255, 255);
        for (int i = 0; i < _maskPixels.Length; i++)
        {
            _maskPixels[i] = dirty;
        }
        _maskChanged = true;

        _dirtRend.sprite = OriginalSprite;
        _dirtRend.drawMode = SpriteDrawMode.Simple;
        _dirtRend.color = Color.white;
        _dirtRend.flipX = _targetRenderer.flipX;
        _dirtRend.flipY = _targetRenderer.flipY;
        _dirtRend.sortingLayerID = _targetRenderer.sortingLayerID;
        _dirtRend.sortingOrder = _targetRenderer.sortingOrder + 1;

        // 기존 그릇 씬처럼 두 렌더러에 같은 부모를 사용
        _dirtRend.transform.localPosition = _targetRenderer.transform.localPosition;
        _dirtRend.transform.localRotation = _targetRenderer.transform.localRotation;
        _dirtRend.transform.localScale = _targetRenderer.transform.localScale;

        if (_propertyBlock == null)
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        Bounds bounds = InitialBounds;
        Texture dirtTexture = _objectData.DirtTexture != null ? _objectData.DirtTexture : Texture2D.whiteTexture;

        _dirtRend.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetTexture(ObjectTexID, OriginalSprite.texture);
        _propertyBlock.SetTexture(DirtTexID, dirtTexture);
        _propertyBlock.SetColor(DirtColorID, _objectData.DirtColor);
        _propertyBlock.SetFloat(DirtTilingID, _objectData.DirtTiling);
        _propertyBlock.SetTexture(CleanMaskID, _cleanMask);
        _propertyBlock.SetVector(LocalRectID, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
        _propertyBlock.SetVector(DirtOffsetID, Vector4.zero);
        _dirtRend.SetPropertyBlock(_propertyBlock);
    }

    protected override void OnPixelChanged(int index, float progress)
    {
        // 그릇 셰이더의 RGB 마스크 형식에 맞춤
        _maskPixels[index] = new Color32(0, 0, 0, 255);
        _maskChanged = true;
    }

    protected override void ApplyVisual()
    {
        if (!_maskChanged)
        {
            return;
        }

        _cleanMask.SetPixels32(_maskPixels);
        _cleanMask.Apply(false, false);
        _maskChanged = false;
    }
}
