using System;
using System.Collections.Generic;
using UnityEngine;


public class CPizzaCut : MonoBehaviour, IMouseDrag
{
    [Header("절단선")]
    [SerializeField] private BoxCollider2D _box;
    [SerializeField] private LineRenderer _cutLine;
    [SerializeField] private float _lineZ = -0.1f;

    [Header("경로 설정")]
    [SerializeField, Min(0.001f)]


    private float _minPointDistance = 0.05f;
    private List<Vector2> _cutPath = new();

    private bool _canCut; 
    private bool _isDrag;

    private const float Epsilon = 0.00001f;

    // 경로는 월드 좌표로 전달
    public event Action<List<Vector2>> OnCutRequested;

    // 조각을 만들때 필요한 경로와 순서를 저장
    private struct SCrossing
    {
        public Vector2 Point;
        public int EdgeIndex;
        public float PathPosition;
    }


    private void OnDisable()
    {
        ClearPath();
    }

    /// <summary>
    /// 초기 세팅 
    /// </summary>
    public void Setting()
    {
        if (_cutLine != null)
        {
            _cutLine.useWorldSpace = true;
            _cutLine.loop = false;
            _cutLine.startWidth = 0.03f;
            _cutLine.endWidth = 0.03f;
        }
        else
        {
            Debug.LogWarning("CPizzaKnife : _cutLine == null");
        }

        ClearPath();
    }

    /// <summary>
    /// 피자가 잘릴 수 있는지 설정
    /// </summary>
    /// <param name="canCut"></param>
    public void SetCanCut(bool canCut)
    {
        _canCut = canCut;

        if (!canCut)
        {
            ClearPath();
        }
    }

    #region 마우스 관련 

    public void OnDragStart(Vector2 worldPos)
    {
        ClearPath();

        if (!_canCut)
        {
            return;
        }

        _isDrag = true;
        AddPoint(worldPos, true);
    }

    public void OnDrag(Vector2 worldPos)
    {
        if (!_canCut || !_isDrag)
            return;

        AddPoint(worldPos, false);
    }

    public void OnDragEnd(Vector2 worldPos)
    {
        if (!_canCut || !_isDrag)
        {
            ClearPath();
            return;
        }

        AddPoint(worldPos, true);
        _isDrag = false;

        // 복사본을 전달하므로 내부 경로를 지워도 안전
        List<Vector2> completedPath = new(_cutPath);

        ClearPath();

        if (completedPath.Count >= 2)
        {
            OnCutRequested?.Invoke(completedPath);
        }
    }

    public void OnDragCancel()
    {
        ClearPath();
    }

    #endregion

    // 새 좌표를 절단 경로에 추가 그 위치까지 선을 갱신하는 함수
    private void AddPoint(Vector2 point, bool force)
    {
        if (_cutPath.Count > 0)
        {
            Vector2 last = _cutPath[_cutPath.Count - 1];
            float distanceSquared = (point - last).sqrMagnitude;

            if (distanceSquared <= Epsilon * Epsilon)
            {
                return;
            }

            if (!force && distanceSquared < _minPointDistance * _minPointDistance)
            {
                return;
            }
        }

        _cutPath.Add(point);

        if (_cutLine == null)
        {
            return;
        }

        _cutLine.positionCount = _cutPath.Count;

        _cutLine.SetPosition(_cutPath.Count - 1, new Vector3(point.x, point.y, _lineZ));
    }

    // 초기화 함수
    private void ClearPath()
    {
        _isDrag = false;
        _cutPath.Clear();

        if (_cutLine != null)
        {
            _cutLine.positionCount = 0;
        }
    }


    // 드래그 경로를 조각의 좌표로 바꿔서 두 조각의 외각선으로 만듬
    // 지정한 조각을 드래그 경로로 나눌 수 있는지 계산 꼭지점을 반환
    // 다각형 절단 알고리즘 
    public bool TryCutPiece(CPizzaPiece piece, List<Vector2> worldPath, out List<Vector2> firstPiece, out List<Vector2> secondPiece)
    {
        firstPiece = null;
        secondPiece = null;

        // 자를 조각이나 경로가 없거나 선분을 만들 최소 두 점이 없다면 계산을 종료
        if (piece == null || worldPath == null || worldPath.Count < 2)
        {
            return false;
        }

        List<Vector2> localPath = new(worldPath.Count);

        // 월드 좌표로 저장된 드래그 경로를 피자 조각 기준의 로컬 좌표로 변환
        for (int i = 0; i < worldPath.Count; i++)
        {
            Vector3 local = piece.transform.InverseTransformPoint(new Vector3(worldPath[i].x, worldPath[i].y, piece.transform.position.z));
            Vector2 point = new Vector2(local.x, local.y);

            if (localPath.Count == 0 || (point - localPath[localPath.Count - 1]).sqrMagnitude > Epsilon * Epsilon)
            {
                localPath.Add(point);
            }
        }

        // 점이 2개 미만 || 경로가 자기 자신과 교차하거나 겹침
        if (localPath.Count < 2 || HasSelfIntersection(localPath))
        {
            return false;
        }

        // 피자 조각의 외곽 꼭짓점을 새 리스트로 복사
        List<Vector2> polygon = new(piece.Vertices);

        // 첫 점과 마지막 점이 피자 내부 또는 경계 위에 있는지 검사
        if (IsInsideOrOnBoundary(localPath[0], polygon) || IsInsideOrOnBoundary(localPath[localPath.Count - 1], polygon))
        {
            return false;
        }

        // 찾은 교차점 정보를 저장할 리스트
        List<SCrossing> crossings = new();

        // 드래그 경로에서 연속된 두 점을 선분 하나로 선택
        for (int pathIndex = 0; pathIndex < localPath.Count - 1; pathIndex++)
        {
            Vector2 start = localPath[pathIndex];
            Vector2 end = localPath[pathIndex + 1];

            // 선택한 드래그 선분을 피자의 모든 외곽 변과 하나씩 비교
            for (int edgeIndex = 0; edgeIndex < polygon.Count; edgeIndex++)
            {
                Vector2 a = polygon[edgeIndex];
                Vector2 b = polygon[(edgeIndex + 1) % polygon.Count];

                // 두 선분이 같은 직선 위에서 일정 구간 겹친다면 절단을 취소
                // 내부에서부터 자르기 같은 구현을 위하면 해당 부분부터 수정 필요
                if (SegmentsOverlap(start, end, a, b))
                {
                    return false;
                }

                // 겹치는 구간이 없다면 두 선분이 한 점에서 만나는지 계산
                if (!TryIntersect(start, end, a, b, out Vector2 point, out float pathT))
                {
                    continue;
                }

                float position = pathIndex + pathT;
                bool duplicate = false;

                // 교차했다면 전체 드래그 경로에서의 순서를 나타내는 값을 만듬
                for (int i = 0; i < crossings.Count; i++)
                {
                    if (Mathf.Abs(crossings[i].PathPosition - position) <= Epsilon)
                    {
                        duplicate = true;
                        break;
                    }
                }

                // 중복이 아니라면 데이터 저장
                if (!duplicate)
                {
                    crossings.Add(new SCrossing { Point = point, EdgeIndex = edgeIndex, PathPosition = position });
                }
            }
        }

        // 한 조각에 대해 진입점 하나 이탈점 하나만 허용
        if (crossings.Count != 2)
        {
            return false;
        }

        // 교차점을 드래그 경로에서 먼저 만난 순서대로 정렬
        crossings.Sort((a, b) => a.PathPosition.CompareTo(b.PathPosition));

        SCrossing entry = crossings[0]; // 진입점
        SCrossing exit = crossings[1];  // 이탈점 

        // 두 교차점이 거의 일치할 경우
        if ((entry.Point - exit.Point).sqrMagnitude <= Epsilon * Epsilon)
        {
            return false;
        }

        // 진입점부터 이탈점까지 실제 절단 경로 추출
        List<Vector2> innerPath = new();
        AddUnique(innerPath, entry.Point);

        // 드래그 경로에서 점 추가
        for (int i = 0; i < localPath.Count; i++)
        {
            if (i > entry.PathPosition + Epsilon && i < exit.PathPosition - Epsilon)
            {
                AddUnique(innerPath, localPath[i]);
            }
        }

        // 피자에서 나간 교차점
        AddUnique(innerPath, exit.Point);

        // 피자 내부나 경계 위인지 확인
        for (int i = 0; i < innerPath.Count - 1; i++)
        {
            Vector2 middle = (innerPath[i] + innerPath[i + 1]) * 0.5f;

            if (!IsInsideOrOnBoundary(middle, polygon))
            {
                return false;
            }
        }

        // 외곽선을 한 방향으로 따라간 후 절단 경로로 돌아옴
        firstPiece = BuildPiece(polygon, entry, exit, innerPath);

        // 첫번째 조각과 같은 경로를 따라가도록 순서를 뒤집고 조각 생성
        List<Vector2> reversedPath = new(innerPath);
        reversedPath.Reverse();
        secondPiece = BuildPiece(polygon, exit, entry, reversedPath);

        // 만들어진 두 조각이 유효한지 확인
        if (firstPiece.Count < 3 || secondPiece.Count < 3 || CalculateArea(firstPiece) <= Epsilon || CalculateArea(secondPiece) <= Epsilon)
        {
            firstPiece = null;
            secondPiece = null;
            return false;
        }

        return true;
    }

    // 조각을 만드는 함수
    private List<Vector2> BuildPiece(List<Vector2> polygon, SCrossing start, SCrossing end, List<Vector2> cutPath)
    {
        List<Vector2> result = new();
        AddUnique(result, start.Point);

        Vector2 edgeStart = polygon[start.EdgeIndex];
        Vector2 edgeEnd = polygon[(start.EdgeIndex + 1) % polygon.Count];

        // 두 교차점이 같은 변에 있고 && 시작점에서 끝점으로 이동하는 방향도 외곽선 진행 방향과 같은지 확인 
        bool direct = start.EdgeIndex == end.EdgeIndex && Vector2.Dot(end.Point - start.Point, edgeEnd - edgeStart) >= 0f;

        // 시작점이 있는 변의 다음 꼭짓점부터 외곽선을 따라 시작
        if (!direct)
        {
            int index = (start.EdgeIndex + 1) % polygon.Count;

            // 목록 끝에 도착하면 순회
            for (int step = 0; step < polygon.Count; step++)
            {
                AddUnique(result, polygon[index]);

                if (index == end.EdgeIndex)
                {
                    break;
                }

                index = (index + 1) % polygon.Count;
            }
        }

        // 끝 교차점을 추가
        AddUnique(result, end.Point);

        // 끝점에서 시작점 방향으로 절단 경로를 연결
        for (int i = cutPath.Count - 2; i > 0; i--)
        {
            AddUnique(result, cutPath[i]);
        }

        // 마지막에 시작점이 중복으로 들어갔다면 제거
        if (result.Count > 1 && (result[0] - result[result.Count - 1]).sqrMagnitude <= Epsilon * Epsilon)
        {
            result.RemoveAt(result.Count - 1);
        }

        return result;
    }

    // 교차점 추가 함수
    private void AddUnique(List<Vector2> points, Vector2 point)
    {
        if (points.Count == 0 || (points[points.Count - 1] - point).sqrMagnitude > Epsilon * Epsilon)
        {
            points.Add(point);
        }
    }

    // 선분 AB와 선분 CD가 만나는지 확인 만난다면 교차 좌표와 AB 위의 위치 비율을 반환하는 함수
    // pint	계산된 교차 좌표, t AB에서 교차한 위치 비율, bool 교차여부
    private bool TryIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out Vector2 point, out float t)
    {
        point = default;
        t = 0f;

        // 각 선분의 방향과 길이를 가진 벡터
        Vector2 r = b - a;
        Vector2 s = d - c;

        // 두 방향 벡터의 외적이 거의 0이면 평행한 것으로 처리
        float denominator = Cross(r, s);
        if (Mathf.Abs(denominator) <= Epsilon)
        {
            return false;
        }

        // A -> C 벡터 계산
        Vector2 difference = c - a;

        // 두 직선의 교차점이 각 시작점에서 어느 비율에 있는지 계산
        float pathT = Cross(difference, s) / denominator;
        float edgeT = Cross(difference, r) / denominator;

        // 실제 선분이 만났는지 여부
        if (pathT < -Epsilon || pathT > 1f + Epsilon || edgeT < -Epsilon || edgeT > 1f + Epsilon)
        {
            return false;
        }

        // pathT 보정 후 실제 교차 좌표 계산 
        t = Mathf.Clamp01(pathT);
        point = a + r * t;
        return true;
    }

    // 두 선분이 같은 직선 위에 있으면서 일정 길이 이상 겹치는지 확인하는 함수
    private bool SegmentsOverlap(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        // A -> B 방향 거리계산 
        Vector2 direction = b - a;
        float length = direction.magnitude;

        // 길이가 짧으면 종료
        if (length <= Epsilon)
        {
            return false;
        }

        // CD 직선이 AB와 같은지 판단
        if (Mathf.Abs(Cross(direction, c - a)) / length > Epsilon || Mathf.Abs(Cross(direction, d - a)) / length > Epsilon)
        {
            return false;
        }

        // 직선 위의 위치를 숫자 하나로 변환 A를 기준으로 C,D가 얼마나 떨어져 있는지 계산
        Vector2 axis = direction / length;
        float cPosition = Vector2.Dot(c - a, axis);
        float dPosition = Vector2.Dot(d - a, axis);

        // 두 구간이 겹치는 범위 계산
        float overlapStart = Mathf.Max(0f, Mathf.Min(cPosition, dPosition));
        float overlapEnd = Mathf.Min(length, Mathf.Max(cPosition, dPosition));

        // 겹치는 길이 확인 후 return
        return overlapEnd - overlapStart > Epsilon;
    }

    // 드래그 경로가 자기 자신과 교차하거나 이전 경로와 겹치는지 검사하는 함수
    private bool HasSelfIntersection(List<Vector2> path)
    {
        // 경로의 선분을 하나씩 선택 다음 선분과 검사
        for (int i = 0; i < path.Count - 1; i++)
        {
            // 바로 되돌아가며 겹치는 경우
            if (i + 2 < path.Count && SegmentsOverlap(path[i], path[i + 1], path[i + 1], path[i + 2]))
            {
                return true;
            }

            // 이웃하지 않은 선분과 교차.겹침 검사
            for (int j = i + 2; j < path.Count - 1; j++)
            {
                if (TryIntersect(path[i], path[i + 1], path[j], path[j + 1], out _, out _) || SegmentsOverlap(path[i], path[i + 1], path[j], path[j + 1]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // 점이 피자 조각의 내부 또는 외곽선 위에 있는지 검사하는 함수
    private bool IsInsideOrOnBoundary(Vector2 point, List<Vector2> polygon)
    {
        bool inside = false;

        // 
        for (int i = 0; i < polygon.Count; i++)
        {
            Vector2 a = polygon[i];
            Vector2 b = polygon[(i + 1) % polygon.Count];
            Vector2 edge = b - a;

            // 외각선 위에 있는지 검사 
            float lengthSquared = edge.sqrMagnitude;

            // 변의 길이가 0에 가까우면 다음으로 
            if (lengthSquared > Epsilon * Epsilon)
            {
                // 선분과 가까운점의 위치를 구함
                float t = Mathf.Clamp01(Vector2.Dot(point - a, edge) / lengthSquared);

                // 그 점의 위치가0에 가까우면 외각선 위에 있다봄 
                if ((point - (a + edge * t)).sqrMagnitude <= Epsilon * Epsilon)
                {
                    return true;
                }
            }

            // 높이를 기준 내부에 있는지 판정
            if ((a.y > point.y) != (b.y > point.y))
            {
                // 점의 높이와 만나는 교차점을 구함 
                float x = a.x + (point.y - a.y) * (b.x - a.x) / (b.y - a.y);

                // 검사할 점에서 오른쪽으로 가상의 선을 뻗고, 피자 외곽선과 교차할 때마다 inside 값을 반전
                // 교차 횟수가 홀수면 점은 내부. 짝수면 외부
                if (point.x < x)
                {
                    inside = !inside;
                }
            }
        }

        return inside;
    }

    // 다각형 꼭짓점으로 조각의 면적을 계산 
    private float CalculateArea(List<Vector2> polygon)
    {
        float sum = 0f;

        for (int i = 0; i < polygon.Count; i++)
        {
            Vector2 a = polygon[i];
            Vector2 b = polygon[(i + 1) % polygon.Count];

            sum += Cross(a, b);
        }

        // 누적값은 다각형 면적의 2배임으로 반으로 나눠줌 
        return Mathf.Abs(sum) * 0.5f;
    }

    // 2D 외적의 Z 성분을 계산
    private float Cross(Vector2 a, Vector2 b)
    {
        return a.x * b.y - a.y * b.x;
    }
}
