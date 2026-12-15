using UnityEngine;

public class CDirtySurface : MonoBehaviour
{
    [Header("렌더러")]
    [SerializeField] private SpriteRenderer _objectRend;
    [SerializeField] private SpriteRenderer _dirtRend;

    [Header("닦기 마스크")]
    [SerializeField] private int _maskResolution = 256;

    private CCleaningObjectSO _objectData;
    private Texture2D _cleanMask;                   // 얼룩의 남은 상태 기록용, _maskPixels의 배열 내용을 셰이더가 읽을 수 있도록 전달하는 텍스처
    private Color32[] _maskPixels;                  // C#이 수정하는 픽셀 색상 배열
    private MaterialPropertyBlock _propertyBlock;   // 특정 렌더러에 적용할 셰이더 속성값을 담는 객체

    // 마스크 픽셀별 초기 얼룩량
    private float[] _dirtWeights;

    private float _initialDirtAmount;
    private float _remainingDirtAmount;

    // 화면 표시와 진행률 계산에서 같은 얼룩 배치를 사용
    private Vector2 _dirtOffset;

    // 모든 인스턴스 공유를 위해 
    private static readonly int ObjectTexID = Shader.PropertyToID("_ObjectTex");
    private static readonly int DirtTexID = Shader.PropertyToID("_DirtTex");
    private static readonly int DirtColorID = Shader.PropertyToID("_DirtColor");
    private static readonly int DirtTilingID = Shader.PropertyToID("_DirtTiling");
    private static readonly int CleanMaskID = Shader.PropertyToID("_CleanMask");
    private static readonly int LocalRectID = Shader.PropertyToID("_LocalRect");
    private static readonly int DirtOffsetID = Shader.PropertyToID("_DirtOffset");

    private void OnDestroy()
    {
        // Texture2D는 유니티 엔진이 관리하는 리소스기에 CG의 정리를 기다리면 안됨
        if (_cleanMask != null)
        {
            Destroy(_cleanMask);
        }
    }

    /// <summary>
    ///  닦을 물건 생성
    /// </summary>
    /// <param name="objectData"></param>
    public void Initialize(CCleaningObjectSO objectData)
    {
        if (objectData == null || objectData.ObjectSprite == null)
        {
            Debug.LogWarning("청소할 물건의 스프라이트가 없습니다.", this);
            return;
        }

        if (_objectRend == null || _dirtRend == null)
        {
            Debug.LogWarning("물건 또는 얼룩 렌더러가 없습니다.", this);
            return;
        }

        _objectData = objectData;

        ApplySprite();
        CreateMask();
        ApplyDirtProperties();
        CalculateInitialDirt();
    }

    // SO의 물건이미지와 닦을 이미지를 겹치는 작업
    private void ApplySprite()
    {
        Sprite sprite = _objectData.ObjectSprite;

        _objectRend.sprite = sprite;
        _dirtRend.sprite = sprite;

        // 두 렌더러는 같은 부모 아래에 배치
        _dirtRend.transform.localPosition = _objectRend.transform.localPosition;
        _dirtRend.transform.localRotation = _objectRend.transform.localRotation;
        _dirtRend.transform.localScale = _objectRend.transform.localScale;

        // Transform크기에 맞게 스프라이트 배치
        _objectRend.drawMode = SpriteDrawMode.Simple;
        _dirtRend.drawMode = SpriteDrawMode.Simple;

        // 색상 초기화 
        _dirtRend.color = Color.white;

        // 얼룩의 rayer를 한단계 높여서 물건보다 위에 있게 지정
        _dirtRend.sortingLayerID = _objectRend.sortingLayerID;
        _dirtRend.sortingOrder = _objectRend.sortingOrder + 1;
    }

    // 닦일 텍스쳐 초가화
    private void CreateMask()
    {
        // 해상도가 같다면 기존 마스크를 재사용
        if (_cleanMask == null || _cleanMask.width != _maskResolution || _cleanMask.height != _maskResolution)
        {
            if (_cleanMask != null)
            {
                Destroy(_cleanMask);
            }

            // 텍스쳐 생성. 가로, 세로, RGBA8비트, 밒맵생성여부, 선형데이터로 취급
            _cleanMask = new Texture2D(_maskResolution, _maskResolution, TextureFormat.RGBA32, false, true);

            // 드래그 범위 밖 처리와 보간 처리
            _cleanMask.wrapMode = TextureWrapMode.Clamp;
            _cleanMask.filterMode = FilterMode.Bilinear;
        }

        // 픽셀에 대응하는 배열 생성
        _maskPixels = new Color32[_maskResolution * _maskResolution];

        ResetDirt();
    }

    /// <summary>
    /// 닦기 상태 초기화
    /// </summary>
    public void ResetDirt()
    {
        if (_cleanMask == null || _maskPixels == null)
        {
            Debug.LogWarning("초기화할 Dirt가 없습니다.", this);
            return;
        }

        // 색상 초기화
        Color32 white = new Color32(255, 255, 255, 255);

        // 픽셀 초기화
        for (int i = 0; i < _maskPixels.Length; i++)
        {
            _maskPixels[i] = white;
        }

        // CPU 메모리에 있는 픽셀 데이터 변경
        _cleanMask.SetPixels32(_maskPixels);
        // GPU 텍스처에 픽셀 데이터 적용 
        _cleanMask.Apply(false, false);
        _remainingDirtAmount = _initialDirtAmount;
    }

    // 얼룩에 필요한 데이터 적용
    private void ApplyDirtProperties()
    {
        // 설정을 담을 블록 있으면 재사용
        if (_propertyBlock == null)
        {
            _propertyBlock = new MaterialPropertyBlock();
        }


        // 로컬 공간의 영역을 가져옴
        Sprite sprite = _objectData.ObjectSprite;
        Bounds bounds = sprite.bounds;

        //SO의 텍스쳐 없으면 기본 텍스쳐 사용
        Texture dirtTexture = _objectData.DirtTexture != null ? _objectData.DirtTexture : Texture2D.whiteTexture;

        // 셰이더 설정 
        _propertyBlock.SetTexture(ObjectTexID, sprite.texture);
        _propertyBlock.SetTexture(DirtTexID, dirtTexture);                                                              // 얼룩무늬
        _propertyBlock.SetColor(DirtColorID, _objectData.DirtColor);                                                    // 얼룩색상
        _propertyBlock.SetFloat(DirtTilingID, _objectData.DirtTiling);                                                  // 반복횟수
        _propertyBlock.SetTexture(CleanMaskID, _cleanMask);                                                             // 닦일 위치를 기록할 마스크

        // 물건의 로컬 좌표를 마스크의 0~1 좌표변환 
        _propertyBlock.SetVector(LocalRectID, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));

        // 얼룩 좌표이동
        //_propertyBlock.SetVector(DirtOffsetID, new Vector4(Random.value, Random.value, 0f, 0f));
        _propertyBlock.SetVector(DirtOffsetID, Vector4.zero);
        _dirtOffset = Vector2.zero;

        // 설정값을 랜더러에 적용
        _dirtRend.SetPropertyBlock(_propertyBlock);
    }


    // 얼룩의 알파값을 변경
    public void Clean(Vector2 previousWorldPosition, Vector2 currentWorldPosition, float radius)
    {
        if (_cleanMask == null || _maskPixels == null || _objectData == null || radius <= 0f)
        {
            Debug.LogWarning("닦을 데이터가 없습니다.", this);
            return;
        }

        Transform surfaceTransform = _dirtRend.transform;
        Bounds bounds = _objectData.ObjectSprite.bounds;

        int width = _cleanMask.width;
        int height = _cleanMask.height;

        // 닦기 경로와 반경을 포함하는 월드 영역
        Vector2 worldMin = Vector2.Min(previousWorldPosition, currentWorldPosition) - Vector2.one * radius;
        Vector2 worldMax = Vector2.Max(previousWorldPosition, currentWorldPosition) + Vector2.one * radius;

        Vector2 localMin = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 localMax = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

        // 월드 영역의 네 모서리를 표면의 로컬 좌표로 변환
        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = new Vector3((i & 1) == 0 ? worldMin.x : worldMax.x, (i & 2) == 0 ? worldMin.y : worldMax.y, surfaceTransform.position.z);

            Vector2 localPoint = surfaceTransform.InverseTransformPoint(corner);

            localMin = Vector2.Min(localMin, localPoint);
            localMax = Vector2.Max(localMax, localPoint);
        }

        // 표면과 겹치지 않으면 처리하지 않음
        if (localMax.x < bounds.min.x || localMin.x > bounds.max.x || localMax.y < bounds.min.y || localMin.y > bounds.max.y)
        {
            return;
        }

        // 로컬 영역을 마스크 픽셀 범위로 변환
        int minX = Mathf.Clamp(Mathf.FloorToInt((localMin.x - bounds.min.x) / bounds.size.x * width), 0, width - 1);
        int maxX = Mathf.Clamp(Mathf.FloorToInt((localMax.x - bounds.min.x) / bounds.size.x * width), 0, width - 1);
        int minY = Mathf.Clamp(Mathf.FloorToInt((localMin.y - bounds.min.y) / bounds.size.y * height), 0, height - 1);
        int maxY = Mathf.Clamp(Mathf.FloorToInt((localMax.y - bounds.min.y) / bounds.size.y * height), 0, height - 1);

        Vector2 segment = currentWorldPosition - previousWorldPosition;

        float segmentLengthSquared = segment.sqrMagnitude;
        float radiusSquared = radius * radius;

        bool changed = false;

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int index = y * width + x;

                // 이미 닦은 픽셀은 제외
                if (_maskPixels[index].r == 0)
                {
                    continue;
                }

                // 픽셀 중심의 로컬 좌표
                Vector3 localPosition = new Vector3(bounds.min.x + (x + 0.5f) / width * bounds.size.x, bounds.min.y + (y + 0.5f) / height * bounds.size.y, 0f);
                Vector2 worldPosition = surfaceTransform.TransformPoint(localPosition);

                // 픽셀에서 가장 가까운 경로 위의 위치
                float t = 0f;

                if (segmentLengthSquared > 0f)
                {
                    t = Mathf.Clamp01(Vector2.Dot(worldPosition - previousWorldPosition, segment) / segmentLengthSquared);
                }

                Vector2 closestPoint = previousWorldPosition + segment * t;

                if ((worldPosition - closestPoint).sqrMagnitude > radiusSquared)
                {
                    continue;
                }

                if (_dirtWeights != null)
                {
                    _remainingDirtAmount = Mathf.Max(0f, _remainingDirtAmount - _dirtWeights[index]);
                }

                _maskPixels[index] = new Color32(0, 0, 0, 255);
                changed = true;
            }
        }

        if (changed)
        {
            _cleanMask.SetPixels32(_maskPixels);
            _cleanMask.Apply(false, false);
        }
    }

    // 각 마스크 픽셀에 대응하는 초기 얼룩량 계산
    private void CalculateInitialDirt()
    {
        Sprite sprite = _objectData.ObjectSprite;
        Texture2D objectTexture = sprite.texture;
        Texture2D dirtTexture = _objectData.DirtTexture;

        _dirtWeights = null;
        _initialDirtAmount = 0f;
        _remainingDirtAmount = 0f;

        if (!objectTexture.isReadable || (dirtTexture != null && !dirtTexture.isReadable))
        {
            Debug.LogError("물건과 얼룩 텍스처의 Read/Write를 활성화해 주세요.", this);
            return;
        }

        int width = _cleanMask.width;
        int height = _cleanMask.height;

        _dirtWeights = new float[width * height];

        Bounds bounds = sprite.bounds;
        Rect spriteRect = sprite.rect;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                float u = (x + 0.5f) / width;
                float v = (y + 0.5f) / height;

                float objectU = (spriteRect.x + u * spriteRect.width) / objectTexture.width;
                float objectV = (spriteRect.y + v * spriteRect.height) / objectTexture.height;

                float objectAlpha = objectTexture.GetPixelBilinear(objectU, objectV).a;
                float dirtAlpha = 1f;

                if (dirtTexture != null && objectAlpha > 0f)
                {
                    float localX = bounds.min.x + u * bounds.size.x;
                    float localY = bounds.min.y + v * bounds.size.y;

                    float dirtU = localX * _objectData.DirtTiling + _dirtOffset.x;
                    float dirtV = localY * _objectData.DirtTiling + _dirtOffset.y;

                    dirtAlpha = dirtTexture.GetPixelBilinear(dirtU, dirtV).a;
                }

                float weight = objectAlpha * dirtAlpha * _objectData.DirtColor.a;

                _dirtWeights[index] = weight;
                _initialDirtAmount += weight;
            }
        }

        _remainingDirtAmount = _initialDirtAmount;
    }

    public float CleanProgress
    {
        get
        {
            if (_dirtWeights == null)
            {
                return 0f;
            }

            // 처음부터 얼룩이 없다면 깨끗한 상태
            if (_initialDirtAmount <= 0f)
            {
                return 1f;
            }

            return Mathf.Clamp01(1f - _remainingDirtAmount / _initialDirtAmount);
        }
    }

}
