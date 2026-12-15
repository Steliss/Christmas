using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CPizzaPiece : MonoBehaviour
{
    [Header("최초 피자 설정")]
    [SerializeField, Min(0.01f)] private float _radius = 2f;
    [SerializeField, Min(3)] private int _vertexCount = 64;

    private readonly List<Vector2> _vertices = new();

    private MeshFilter _meshFilter;
    private Mesh _mesh;

    private float _area;
    private float _textureRadius;

    private const float Epsilon = 0.0001f;

    public List<Vector2> Vertices => _vertices;
    public float Area => _area;
    public float TextureRadius => _textureRadius;

    private void OnDestroy()
    {
        if (_mesh != null)
        {
            Destroy(_mesh);
        }
    }

    /// <summary>
    /// _vertexCount 만큼의 꼭짓점을 가지는 피자 생성
    /// </summary>
    public void CreateCircle()
    {
        List<Vector2> vertices = new(_vertexCount);

        for (int i = 0; i < _vertexCount; i++)
        {
            float angle = 2f * Mathf.PI * i / _vertexCount;

            vertices.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * _radius);
        }

        Initialize(vertices, _radius);
    }

    // 받은 꼭짓점을 정리 메시로 만들 수 있는지 확인한 뒤 조각에 적용
    public void Initialize(List<Vector2> vertices, float textureRadius)
    {
        if (vertices == null || vertices.Count < 3 || textureRadius <= 0f)
        {
            Debug.LogError("생성 데이터가 올바르지 않습니다.", this);
            return; 
        }

        // 받은 좌표를 정리할 임시 리스트
        List<Vector2> copiedVertices = new(vertices.Count);

        // 거리가 거의 0인 점을 정리
        for (int i = 0; i < vertices.Count; i++)
        {
            Vector2 point = vertices[i];

            // 연속된 중복 점 제외
            if (copiedVertices.Count == 0 || (copiedVertices[copiedVertices.Count - 1] - point).sqrMagnitude > Epsilon * Epsilon)
            {
                copiedVertices.Add(point);
            }
        }

        // 처리코드에서 연결함으로 마지막과 시작점이 반복되어 있다면 제거
        if (copiedVertices.Count > 1 && (copiedVertices[0] - copiedVertices[copiedVertices.Count - 1]).sqrMagnitude <= Epsilon * Epsilon)
        {
            copiedVertices.RemoveAt(copiedVertices.Count - 1);
        }

        // 거리는 있지만 외곽선의 방향을 바꾸지 않는 중간 점을 정리
        RemoveCollinearVertices(copiedVertices);

        // 점이 줄었으니 조건 다시 확인
        if (copiedVertices.Count < 3)
        {
            Debug.LogError("유효한 꼭짓점이 부족합니다.", this);
            return;
        }

        // 면적과 꼭짓점 방향 확인
        float signedArea = CalculateSignedArea(copiedVertices);

        // 실제 면적을 확인
        if (Mathf.Abs(signedArea) <= Epsilon)
        {
            Debug.LogError("피자 조각의 면적이 너무 작습니다.", this);
            return;
        }

        // 삼각분할 계산을 위해 반시계 방향으로 통일
        if (signedArea < 0f)
        {
            copiedVertices.Reverse();
        }

        // 조각 내부를 채울 삼각형들을 계산 triangles은 꼭짓점의 인덱스를 세 개씩 저장
        if (!TryTriangulate(copiedVertices, out List<int> triangles))
        {
            Debug.LogError("삼각분할에 실패했습니다. 외곽선 순서와 교차 여부를 확인하세요.", this);
            return;
        }

        // 기존 목록을 새 목록으로 교체
        _vertices.Clear();
        _vertices.AddRange(copiedVertices);

        // 이미지 좌표 계산에 사용할 최초 반지름과 조각 면적을 저장
        _textureRadius = textureRadius;
        _area = Mathf.Abs(signedArea);

        // 삼각형 인덱스로 메시 갱신
        CreateMesh(triangles);
    }


    // 일직선 위의 불필요한 중간 꼭짓점 제거
    private void RemoveCollinearVertices(List<Vector2> vertices)
    {
        bool removed = true;

        while (removed && vertices.Count > 3)
        {
            removed = false;

            for (int i = 0; i < vertices.Count; i++)
            {
                Vector2 previous = vertices[(i - 1 + vertices.Count) % vertices.Count];
                Vector2 current = vertices[i];
                Vector2 next = vertices[(i + 1) % vertices.Count];
                Vector2 edge = next - previous;

                if (edge.sqrMagnitude <= Epsilon * Epsilon)
                {
                    continue;
                }

                float distance = Mathf.Abs(Cross(edge, current - previous)) / edge.magnitude;

                bool isBetween = Vector2.Dot(current - previous, current - next) <= 0f;

                if (distance <= Epsilon && isBetween)
                {
                    vertices.RemoveAt(i);
                    removed = true;
                    break;
                }
            }
        }
    }

    // 꼭짓점 목록으로 다각형의 면적과 꼭짓점이 나열된 방향을 구하는 함수
    private float CalculateSignedArea(List<Vector2> vertices)
    {
        float sum = 0f;


        for (int i = 0; i < vertices.Count; i++)
        {
            // 다음 꼭지점을 가져와서 계산에 쓰되 마지막과 첫 꼭지점을 이어줌
            Vector2 current = vertices[i];
            Vector2 next = vertices[(i + 1) % vertices.Count];

            // 두 점의 좌표를 교차해서 곱한 차이를 누적
            sum += (current.x * next.y - next.x * current.y) * 0.5f;
        }

        // 양수: 반시계 방향 / 음수: 시계 방향
        return sum;
    }

    // 피자 조각의 외곽선 안쪽을 삼각형들로 채우는 함수
    // Ear Clipping은 외곽에서 안전하게 떼어낼 수 있는 삼각형을 하나씩 찾는 방식 // 삼각분할 알고리즘
    private bool TryTriangulate(List<Vector2> vertices, out List<int> triangles)
    {
        triangles = new List<int>((vertices.Count - 2) * 3); // 완성된 삼각형들의 꼭짓점 인덱스
        List<int> remaining = new(vertices.Count);           // 아직 삼각분할에 남아 있는 꼭짓점 인덱스

        // 모든 꼭짓점을 남은 목록에 넣음 인덱스 저장
        for (int i = 0; i < vertices.Count; i++)
        {
            remaining.Add(i);
        }

        Vector2 a;
        Vector2 b;
        Vector2 c;

        // 연속된 세 점을 삼각형 후보로 선택 마지막 하나가 남을 때까지 반복
        while (remaining.Count > 3)
        {
            bool foundEar = false;

            for (int i = 0; i < remaining.Count; i++)
            {
                // 남아 있는 외곽선에서 이전 점 A, 현재 점 B, 다음 점 C를 골라 삼각형 후보로 만듬
                int previousIndex = remaining[(i - 1 + remaining.Count) % remaining.Count];
                int currentIndex = remaining[i];
                int nextIndex = remaining[(i + 1) % remaining.Count];

                a = vertices[previousIndex];
                b = vertices[currentIndex];
                c = vertices[nextIndex];

                // 조건 1. B가 볼록한 모서리인가
                if (Cross(b - a, c - a) <= Epsilon)
                {
                    continue;
                }

                bool containsVertex = false;

                // 조건 2. 삼각형 안이나 경계에 다른 꼭짓점이 없는가
                for (int j = 0; j < remaining.Count; j++)
                {
                    int index = remaining[j];

                    if (index == previousIndex || index == currentIndex || index == nextIndex)
                    {
                        continue;
                    }

                    // 다른 꼭짓점이 들어 있다면 그 삼각형을 떼어낼 때 남은 외곽선과 충돌할 수 있으므로 제외
                    if (IsPointInTriangle(vertices[index], a, b, c))
                    {
                        containsVertex = true;
                        break;
                    }
                }

                if (containsVertex)
                {
                    continue;
                }

                // 삼각형을 저장하고 가운데 점을 작업 목록에서 제거
                // A → C → B 순서로 넣어 메시가 일반적인 2D 카메라 쪽인 -Z를 향하게 만들어 삼각형 하나를 결과에 저장 
                triangles.Add(previousIndex);
                triangles.Add(nextIndex);
                triangles.Add(currentIndex);

                // B를 작업 목록에서 제거
                remaining.RemoveAt(i);

                foundEar = true;
                break;
            }

            // 떼어낼 삼각형을 찾지 못했다면 실패로 처리
            if (!foundEar)
            {
                return false;
            }
        }

        // 아직 처리하지 않은 꼭짓점의 원본 인덱스를 가지고 마지막 삼각형을 만듬
        a = vertices[remaining[0]];
        b = vertices[remaining[1]];
        c = vertices[remaining[2]];

        // 벡터 외적 값 계산    
        if (Cross(b - a, c - a) <= Epsilon)
        {
            return false;
        }

        // 삼각형 저장
        triangles.Add(remaining[0]);
        triangles.Add(remaining[2]);
        triangles.Add(remaining[1]);

        return true;
    }

    // 반시계 방향 삼각형의 내부 또는 경계에 있는지 확인
    private bool IsPointInTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c)
    {
        return Cross(b - a, point - a) >= -Epsilon && Cross(c - b, point - b) >= -Epsilon && Cross(a - c, point - c) >= -Epsilon;
    }

    // 두 2D 벡터의 방향 관계 및 두 벡터가 만드는 넓이를 계산
    private float Cross(Vector2 a, Vector2 b)
    {
        return a.x * b.y - a.y * b.x;
    }


    private void CreateMesh(List<int> triangles)
    {
        // 메시필터 연결코드
        if (_meshFilter == null)
        {
            _meshFilter = GetComponent<MeshFilter>();
        }

        // 메시가 없다면 새로 만들고 MeshFilter에 연결
        if (_mesh == null)
        {
            _mesh = new Mesh();
            _mesh.name = "PizzaPieceMesh";
            _meshFilter.sharedMesh = _mesh;
        }

        int count = _vertices.Count;

        Vector3[] positions = new Vector3[count]; // 메시에서 꼭짓점이 놓일 로컬 위치
        Vector2[] uvs = new Vector2[count];       // 해당 꼭짓점에 대응할 이미지 위치

        // 
        for (int i = 0; i < count; i++)
        {
            // 저장된 2D 좌표를 메시가 사용하는 3D 좌표로 변환
            Vector2 point = _vertices[i];
            positions[i] = new Vector3(point.x, point.y, 0f);

            // 피자 이미지 좌표 계산 // 조각에서 최초 피자의 이미지 좌표를 유지
            uvs[i] = point / (_textureRadius * 2f) + Vector2.one * 0.5f;
        }

        // 기존 메시 데이터를 비우고 새 메시데이터 기입
        _mesh.Clear();
        _mesh.vertices = positions;
        _mesh.uv = uvs;
        _mesh.SetTriangles(triangles, 0); // 원본 메시를 사용

        //_mesh.RecalculateNormals(); // 법선 벡터 계산 
        _mesh.RecalculateBounds(); // 로컬 경계 상자를 다시 계산 // 유니티 카메라 인식
    }

}