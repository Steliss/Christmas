using System;
using UnityEngine;

// 드래그를 통한 알파값 조절이 필요한 경우 쓰이는 추상 클래스
public abstract class CCleanSurface : MonoBehaviour
{
    [Header("원본 이미지")]
    [SerializeField] protected SpriteRenderer _targetRenderer;
    [SerializeField, Range(32, 1024)] private int _resolution = 256;

    private float[] _weights;           // 각 칸이 전체 진행률에서 차지하는 비율
    private float[] _progressValues;    // 각 칸의 작업 진행률
    private double _totalWeight;        // 모든 칸의 가중치 합계
    private double _totalProgress;      // 각 칸의 (가중치 * 진행률)
    private int _remainingCells;        // 아직 완료되지 않은 칸 수 

    public bool IsInitialized { get; private set; }
    public float Progress
    {
        get
        {
            if (!IsInitialized)
            {
                return 0f;
            }

            if (_remainingCells == 0)
            {
                return 1f;
            }

            return Mathf.Clamp01((float)(_totalProgress / _totalWeight));
        }
    }
    protected Sprite OriginalSprite { get; private set; }
    protected Bounds InitialBounds { get; private set; }

    /// <summary>
    /// 초기화 작업. 처음에만 호출 차후 초기화시 ResetSurface
    /// </summary>
    /// <returns></returns>
    public bool Initialize()
    {
        IsInitialized = false;
        if (_targetRenderer == null || _targetRenderer.drawMode != SpriteDrawMode.Simple)
        {
            Debug.LogError("Simple 모드의 대상 SpriteRenderer를 지정해 주세요.", this);
            return false;
        }

        // 판정 이미지를 반환
        OriginalSprite = OnInitialize();
        if (OriginalSprite == null)
        {
            return false;
        }

        if (OriginalSprite.packed || !OriginalSprite.texture.isReadable)
        {
            Debug.LogError("판정용 Sprite는 아틀라스에 패킹하지 않고 Read/Write를 활성화해 주세요.", this);
            return false;
        }

        // 격자를 시작 상태로 초기화
        InitialBounds = OriginalSprite.bounds;
        int count = _resolution * _resolution;

        // 판정용 사각형 로컬 위치와 크기 저장
        if (_weights == null || _weights.Length != count)
        {
            _weights = new float[count];
            _progressValues = new float[count];
        }


        BuildWeights();

        // 작업가능한 칸이 없음
        if (_totalWeight <= 0d)
        {
            Debug.LogError("판정 가능한 영역이 없습니다. 원본 이미지와 가중치를 확인해 주세요.", this);
            return false;
        }

        IsInitialized = true;
        ResetSurface();
        return true;
    }


    public bool ContainsPoint(Vector2 worldPosition)
    {
        if (!IsInitialized) return false;

        Vector3 point = _targetRenderer.transform.InverseTransformPoint(worldPosition) - InitialBounds.min;
        int x = Mathf.FloorToInt(point.x * _resolution / InitialBounds.size.x);
        int y = Mathf.FloorToInt(point.y * _resolution / InitialBounds.size.y);
        return x >= 0 && x < _resolution && y >= 0 && y < _resolution
            && _weights[y * _resolution + x] > 0f;
    }

    // 각 칸에 가중치 계산
    private void BuildWeights()
    {
        Texture2D texture = OriginalSprite.texture;
        Rect rect = OriginalSprite.rect;
        _totalWeight = 0d;

        for (int y = 0; y < _resolution; y++)
        {
            for (int x = 0; x < _resolution; x++)
            {
                Vector2 uv = new Vector2((x + 0.5f) / _resolution, (y + 0.5f) / _resolution);
                float u = (rect.x + uv.x * rect.width) / texture.width;
                float v = (rect.y + uv.y * rect.height) / texture.height;
                float alpha = texture.GetPixelBilinear(u, v).a;
                float weight = alpha > 0f ? CalculateWeight(alpha, uv) : 0f;

                if (!(weight > 0f) || float.IsInfinity(weight))
                {
                    weight = 0f;
                }

                _weights[y * _resolution + x] = weight;
                _totalWeight += weight;
            }
        }
    }

    /// <summary>
    /// 칸별 진행률 변경 / 외형 복구
    /// </summary>
    public void ResetSurface()
    {
        if (!IsInitialized) return;

        _targetRenderer.sprite = OriginalSprite;
        _totalProgress = 0d;
        _remainingCells = 0;
        Array.Clear(_progressValues, 0, _progressValues.Length);
        for (int i = 0; i < _weights.Length; i++)
        {
            if (_weights[i] > 0f) _remainingCells++;
        }

        OnResetVisual(_resolution);
        ApplyVisual();
    }

    /// <summary>
    /// 드래그에 대한 이동 반영
    /// </summary>
    /// <param name="previousPosition"></param>
    /// <param name="currentPosition"></param>
    /// <param name="radius"> 작업 반경</param>
    /// <param name="amount"> 한프레임에 적용할 작업량</param>
    public void Clean(Vector2 previousPos, Vector2 currentPos, float radius, float amount)
    {
        if (!IsInitialized || _remainingCells == 0 || radius <= 0f || amount <= 0f)
        {
            return;
        }

        // 월드 좌표
        Matrix4x4 world = _targetRenderer.transform.localToWorldMatrix;

        // 좌우로 뒤집혀 있으면 로컬 X축의 방향을 반대로
        if (_targetRenderer.flipX)
        {
            Vector4 xColumn = world.GetColumn(0);
            Vector4 flippedXColumn = -xColumn;

            world.SetColumn(0, flippedXColumn);
        }

        // 상하로 뒤집혀 있으면 로컬 Y축의 방향을 반대로
        if (_targetRenderer.flipY)
        {
            Vector4 yColumn = world.GetColumn(1);
            Vector4 flippedYColumn = -yColumn;

            world.SetColumn(1, flippedYColumn);
        }

        // 역행렬을 구할 수 없으면 이번 Clean() 호출을 종료
        float determinant = world.determinant;

        if (determinant == 0f)
        {
            return;
        }

        // 로컬 좌표 
        Matrix4x4 local = world.inverse;
        Vector2 a = local.MultiplyPoint3x4(new Vector3(previousPos.x, previousPos.y, 0));
        Vector2 b = local.MultiplyPoint3x4(new Vector3(currentPos.x, currentPos.y, 0));

        // 로컬 좌표로 작업 반경 변환
        Vector2 padding = radius * new Vector2(Mathf.Sqrt(local.m00 * local.m00 + local.m01 * local.m01), Mathf.Sqrt(local.m10 * local.m10 + local.m11 * local.m11));

        // 사각형을 격자 시점으로 바꿈
        Vector2 origin = InitialBounds.min;
        Vector2 cell = (Vector2)InitialBounds.size / _resolution;
        Vector2 min = Vector2.Min(a, b) - padding - origin;
        Vector2 max = Vector2.Max(a, b) + padding - origin;

        // 배열에서 검사할 범위를 구함
        int x0 = Mathf.Max(0, Mathf.FloorToInt(min.x / cell.x));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(min.y / cell.y));
        int x1 = Mathf.Min(_resolution - 1, Mathf.FloorToInt(max.x / cell.x));
        int y1 = Mathf.Min(_resolution - 1, Mathf.FloorToInt(max.y / cell.y));

        // 이전 위치에서 현재 위치까지의 이동 방향과 거리
        Vector2 segment = currentPos - previousPos;
        
        bool changed = false;

        // 앞에서 구한 사각형을 한 칸씩 검사 도구가 실제로 닿은 칸에 작업량을 누적
        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                // 현재 칸을 찾고 처리할 가치가 있는지 확인
                int index = y * _resolution + x;
                float before = _progressValues[index];

                if (_weights[index] <= 0f || before >= 1f)
                {
                    continue;
                }

                // 칸 중심이 도구 반경 안에 머문 비율 계산
                Vector3 center = new Vector3(origin.x + (x + 0.5f) * cell.x, origin.y + (y + 0.5f) * cell.y, 0f);
                Vector2 point = world.MultiplyPoint3x4(center);
                float exposure = GetExposure(point - previousPos, segment, segment.sqrMagnitude, radius* radius);

                if (exposure <= 0f)
                {
                    continue;
                }

                // 이동 후
                float after = Mathf.Clamp(CalculateProgress(before, amount * exposure), before, 1f);

                if (!(after > before))
                {
                    continue;
                }

                // 칸별 진행률과 전체 진행률 갱신
                _progressValues[index] = after;
                _totalProgress += ((double)after - before) * _weights[index];

                if (after >= 1f)
                {
                    _remainingCells--;
                }

                OnPixelChanged(index, after);
                changed = true;
            }
        }

        if (changed)
        {
            ApplyVisual();
        }
    }

    // 한 프레임 동안 작업량을 시간비율에 따라 0~1로 변환
    private static float GetExposure(Vector2 offset, Vector2 segment, float lengthSquared, float radiusSquared)
    {
        // 도구가 멈취있는 경우 
        if (lengthSquared == 0f)
        {
            // 안에 있으면 1, 밖이면 0
            return offset.sqrMagnitude <= radiusSquared ? 1f : 0f;
        }

        // 칸이 지나가는 가까운 위치 
        float t = Vector2.Dot(offset, segment) / lengthSquared;
        float distanceSquared = (offset - segment * t).sqrMagnitude;

        // 이동 동선이 작업반경에서 벗어나거나 경계에만 닿는 경우 
        if (distanceSquared >= radiusSquared)
        {
            return 0f;
        }

        // 들어온 시점과 벗어난 시점 계산 
        float halfTime = Mathf.Sqrt((radiusSquared - distanceSquared) / lengthSquared);
        float enter = Mathf.Max(0f, t - halfTime);
        float exit = Mathf.Min(1f, t + halfTime);
        return Mathf.Max(0f, exit - enter);
    }

    // 남아있는 작업칸을 전부 작업처리 후 외형 적용 
    public void Complete()
    {
        // 초기화 성공전 || 유효칸이 모두 완료
        if (!IsInitialized || _remainingCells == 0)
        {
            Debug.Log("작업 완료로 인한 Complete 종료");
            return;
        }

        // 남은칸의 결과물 변경
        for (int i = 0; i < _weights.Length; i++)
        {
            // 이미 완료된 칸은 건너뜀
            if (_weights[i] <= 0f || _progressValues[i] >= 1f)
            {
                continue;
            }

            _progressValues[i] = 1f;
            OnPixelChanged(i, 1f);
        }

        // 진행 반영
        _remainingCells = 0;
        _totalProgress = _totalWeight;
        ApplyVisual();
    }


    protected abstract Sprite OnInitialize();
    protected virtual float CalculateWeight(float objectAlpha, Vector2 uv) => objectAlpha;
    protected virtual float CalculateProgress(float current, float amount) => current + amount;
    protected virtual void OnPixelChanged(int index, float progress) { }

    protected virtual void OnResetVisual(int resolution) { }
    protected abstract void ApplyVisual();
}
