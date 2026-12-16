using UnityEngine;


public class CCleanDogWash : CCleanSurface
{
    [Header("거품 표시")]
    [SerializeField] private SpriteRenderer _foamRenderer;
    [SerializeField] private Texture2D _foamTexture; // 거품에서 들고와도 되는게 로딩 순서 문제가 있어 따로 넣어줌


    private static readonly int FoamTexId = Shader.PropertyToID("_FoamTex");
    private static readonly int CleanMaskId = Shader.PropertyToID("_CleanMask");
    private static readonly int LocalRectId = Shader.PropertyToID("_LocalRect");

    private Sprite _startSprite;
    private Texture2D _cleanMask;
    private Color32[] _maskPixels;
    private MaterialPropertyBlock _propertyBlock;
    private bool _maskChanged;

    private void OnDestroy()
    {
        if (_cleanMask != null)
        {
            Destroy(_cleanMask);
        }
    }


    // 거품 표시 
    protected override Sprite OnInitialize()
    {
        if (_foamRenderer == null || _foamRenderer == _targetRenderer || _foamRenderer.transform.parent != _targetRenderer.transform)
        {
            Debug.LogError("대상 렌더러의 직계 자식에 거품 SpriteRenderer를 연결해 주세요.", this);
            return null;
        }

        _foamRenderer.enabled = false;

        if (_foamTexture == null || !_foamTexture.isReadable)
        {
            Debug.LogError("Read/Write가 활성화된 거품 텍스처를 연결해 주세요.", this);
            return null;
        }

        Material material = _foamRenderer.sharedMaterial;

        if (material == null || !material.HasProperty(FoamTexId) || !material.HasProperty(CleanMaskId) || !material.HasProperty(LocalRectId))
        {
            Debug.LogError("거품 렌더러에 CleanDogFoam 머티리얼을 연결해 주세요.", this);
            return null;
        }

        if (_startSprite == null)
        {
            _startSprite = _targetRenderer.sprite;
        }

        return _startSprite;
    }

    // 가중치 계산
    protected override float CalculateWeight(float objectAlpha, Vector2 uv)
    {
        float foamAlpha = _foamTexture.GetPixelBilinear(uv.x, uv.y).a;
        return objectAlpha * foamAlpha;
    }

    // 씻기 전 상태로 복구 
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

        for (int i = 0; i < _maskPixels.Length; i++)
        {
            // 알파 1은 거품이 남은 상태
            _maskPixels[i] = new Color32(255, 255, 255, 255);
        }

        _maskChanged = true;

        _foamRenderer.sprite = OriginalSprite;
        _foamRenderer.drawMode = SpriteDrawMode.Simple;
        _foamRenderer.sortingOrder = _targetRenderer.sortingOrder + 1;
        _foamRenderer.transform.localPosition = Vector3.zero;
        _foamRenderer.transform.localRotation = Quaternion.identity;
        _foamRenderer.transform.localScale = Vector3.one;

        if (_propertyBlock == null)
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        // 셰이더가 필요한 부분을 랜더러에 전달
        Bounds bounds = InitialBounds;
        _foamRenderer.GetPropertyBlock(_propertyBlock);
        
        _propertyBlock.SetTexture(FoamTexId, _foamTexture); // 거품의 모양과 색
        _propertyBlock.SetTexture(CleanMaskId, _cleanMask); // 거품의 알파값
        _propertyBlock.SetVector(LocalRectId, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));   // 로컬좌표를 텍스쳐 좌표로 전환기준 

        // 설정을 적용 
        _foamRenderer.SetPropertyBlock(_propertyBlock);
        _foamRenderer.enabled = true;
    }

    // 씻기의 진행도를 알파로 변환 적용
    protected override void OnPixelChanged(int index, float progress)
    {
        // 진행률을 거품으로 전환 
        byte alpha = (byte)Mathf.RoundToInt((1f - progress) * 255f);

        // 마스크에 표시되는 값이 달라졌을때만
        if (_maskPixels[index].a == alpha)
        {
            return;
        }

        _maskPixels[index].a = alpha;
        _maskChanged = true;
    }

    // 배열에 쌓인 알파 변경을 실제 화면에 반영
    protected override void ApplyVisual()
    {
        if (!_maskChanged)
        {
            return;
        }

        _cleanMask.SetPixels32(_maskPixels); // 배열 전체를 텍스처의 CPU 쪽 데이터에 복사
        _cleanMask.Apply(false, false);      // 데이터를 GPU에 반영

        _maskChanged = false;

        // 진행률이 1일시 랜더러를 꺼줌
        if (Progress >= 1f)
        {
            _foamRenderer.enabled = false;
        }
    }

}
