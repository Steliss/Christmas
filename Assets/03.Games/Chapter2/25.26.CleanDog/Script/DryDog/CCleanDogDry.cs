using UnityEngine;

public class CCleanDogDry : CCleanSurface
{
    [Header("건조 단계 젖음->마름")]
    [SerializeField] private Sprite[] _drySprites;

    private static readonly int DryMaskId = Shader.PropertyToID("_DryMask");
    private static readonly int MiddleTexId = Shader.PropertyToID("_MiddleTex");
    private static readonly int MiddleRectId = Shader.PropertyToID("_MiddleRect");
    private static readonly int HasMiddleId = Shader.PropertyToID("_HasMiddle");
    private static readonly int DryTexId = Shader.PropertyToID("_DryTex");
    private static readonly int DryRectId = Shader.PropertyToID("_DryRect");
    private static readonly int LocalRectId = Shader.PropertyToID("_LocalRect");

    private Texture2D _dryMask;
    private Color32[] _maskPixels;
    private MaterialPropertyBlock _propertyBlock;
    private bool _maskChanged;
    private bool _showFullyDry;


    private void OnDestroy()
    {
        if (_dryMask != null)
        {
            Destroy(_dryMask);
        }
    }

    // 판정 이미지 생성
    protected override Sprite OnInitialize()
    {
        // 스프라이트의 좌표계산 가능 여부 확인
        for (int i = 0; i < _drySprites.Length; i++)
        {
            if (_drySprites[i] == null || _drySprites[i].packed)
            {
                Debug.LogError($"건조 단계 {i}에 아틀라스에 패킹되지 않은 Sprite를 지정해 주세요.", this);
                return null;
            }
        }

        // 머테리얼 이름 확인
        Material material = _targetRenderer.sharedMaterial;
        if (material == null || material.shader.name != "MiniGame/CleanDogDry")
        {
            Debug.LogError("강아지 SpriteRenderer에 CleanDogDry 머티리얼을 지정해 주세요.", this);
            return null;
        }

        return _drySprites[0];
    }

    // 외형 초기화
    protected override void OnResetVisual(int resolution)
    {
        if (_dryMask == null || _dryMask.width != resolution)
        {
            if (_dryMask != null)
            {
                Destroy(_dryMask);
            }

            _dryMask = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
            _dryMask.wrapMode = TextureWrapMode.Clamp;
            _dryMask.filterMode = FilterMode.Bilinear;
            _maskPixels = new Color32[resolution * resolution];
        }

        // 마스크 알파 0은 젖은 상태
        System.Array.Clear(_maskPixels, 0, _maskPixels.Length);
        _maskChanged = true;
        _showFullyDry = false;

        if (_propertyBlock == null)
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        Sprite dry = _drySprites[_drySprites.Length - 1];
        bool hasMiddle = _drySprites.Length == 3;
        Sprite middle = hasMiddle ? _drySprites[1] : dry;
        Bounds bounds = InitialBounds;

        _targetRenderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetTexture(DryMaskId, _dryMask);
        _propertyBlock.SetTexture(MiddleTexId, middle.texture);
        _propertyBlock.SetVector(MiddleRectId, GetTextureRect(middle));
        _propertyBlock.SetFloat(HasMiddleId, hasMiddle ? 1f : 0f);
        _propertyBlock.SetTexture(DryTexId, dry.texture);
        _propertyBlock.SetVector(DryRectId, GetTextureRect(dry));
        _propertyBlock.SetVector(LocalRectId, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
        _targetRenderer.SetPropertyBlock(_propertyBlock);
    }

    // 진행률을 마스크 픽셀의 알파로 기록하는 함수
    protected override void OnPixelChanged(int index, float progress)
    {
        byte alpha = (byte)Mathf.RoundToInt(progress * 255f);
        if (_maskPixels[index].a == alpha)
        {
            return;
        }

        _maskPixels[index].a = alpha;
        _maskChanged = true;
    }

    // 외형 변화 적용
    protected override void ApplyVisual()
    {
        if (Progress >= 1f)
        {
            if (!_showFullyDry)
            {
                _targetRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetTexture(DryMaskId, Texture2D.whiteTexture);
                _targetRenderer.SetPropertyBlock(_propertyBlock);
                _showFullyDry = true;
            }

            return;
        }

        if (_maskChanged)
        {
            _dryMask.SetPixels32(_maskPixels);
            _dryMask.Apply(false, false);
            _maskChanged = false;
        }
    }

    // 원본 텍스처에서 차지하는 영역을 픽셀 단위에서 0~1 UV 단위로 바꾸는 함수
    private static Vector4 GetTextureRect(Sprite sprite)
    {
        Rect rect = sprite.rect;
        Texture2D texture = sprite.texture;
        return new Vector4(rect.x / texture.width, rect.y / texture.height, rect.width / texture.width, rect.height / texture.height);
    }
}
