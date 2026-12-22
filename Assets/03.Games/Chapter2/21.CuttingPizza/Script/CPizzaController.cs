using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CPizzaController : CMiniGame
{
    [SerializeField] private CPizzaCut _cut;
    [SerializeField] private CPizzaPiece _piece;
    [SerializeField, Min(0f)] private float _pieceGap = 0.15f;
    [SerializeField] private TextMeshProUGUI _text;

    [Header("면적 판정")]
    [SerializeField, Range(0f, 1f)] private float _allowedDifference = 0.1f;

    private List<CPizzaPiece> _pieces = new();

    private float _totalArea;

    private void OnEnable()
    {
        _cut.OnCutRequested += CutPieces;
    }

    private void OnDisable()
    {
        _cut.OnCutRequested -= CutPieces;
        _cut.SetCanCut(false);
    }

    public override void StartGame()
    {
        // 진행 중인 게임을 중복 초기화하지 않음
        if (_condition == EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Ready;

        _cut.SetCanCut(false);
        _cut.Setting();

        _targetValue = Random.Range(2, 5);
        _currentValue = 0f;

        // 보관 중인 최초 원판을 다시 사용
        _piece.gameObject.SetActive(true);
        _piece.CreateCircle();

        _pieces.Add(_piece);

        _totalArea = _piece.Area;
        _currentValue = _pieces.Count;

        // ※ TODO : Test
        Debug.Log($"목표 개수 : {_targetValue}");
         

        PlayingGame();
    }

    public override void PlayingGame()
    {
        if (_condition != EGameCondition.Ready)
        {
            return;
        }

        _text.text = $"자르기 목표값 : {_targetValue}";
        _condition = EGameCondition.Playing;
        _cut.SetCanCut(true);
    }

    public override void WinGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Win;
        _text.text = "";

        GameEnd();
        NotifyGameEnd(true);
    }

    public override void LossGame()
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        _condition = EGameCondition.Loss;
        _text.text = "";

        GameEnd();
        NotifyGameEnd(false);

    }

    private void GameEnd()
    {
        _cut.SetCanCut(false);
        ClearPieces();
    }

    // 잘린 피자에 대한 나눔 처리
    private void CutPieces(List<Vector2> worldPath)
    {
        if (_condition != EGameCondition.Playing)
        {
            return;
        }

        bool isCut = false;

        // 이번 절단 처리 시작 시 목록에 있던 조각만 검사
        for (int i = _pieces.Count - 1; i >= 0; i--)
        {
            CPizzaPiece source = _pieces[i];

            // 조각이 유효한지 확인하고 절단을 시도
            if (source == null || !source.isActiveAndEnabled || source.Area <= 0f || !_cut.TryCutPiece(source, worldPath, out List<Vector2> firstVertices, out List<Vector2> secondVertices))
            {
                continue;
            }

            // 원본 조각 복제 같은 부모 아래에 배치
            Transform parent = source.transform.parent;
            CPizzaPiece first = Instantiate(source, parent, false);
            CPizzaPiece second = Instantiate(source, parent, false);

            // 복제한 오브젝트를 각각 잘린 모양으로 변경
            first.Initialize(firstVertices, source.TextureRadius);
            second.Initialize(secondVertices, source.TextureRadius);

            // 유효하지 않은 조각이 만들어졌다면 새 조각들을 제거
            if (first.Area <= 0f || second.Area <= 0f)
            {
                first.gameObject.SetActive(false);
                second.gameObject.SetActive(false);

                Destroy(first.gameObject);
                Destroy(second.gameObject);
                continue;
            }

            // 조각의 중심끼리 방향 계산 후 간격만큼 이동
            Vector3 direction = (GetWorldCenter(second) - GetWorldCenter(first)).normalized;
            Vector3 offset = direction * _pieceGap;

            first.transform.position -= offset;
            second.transform.position += offset;

            // 관리 목록 갱신
            _pieces.RemoveAt(i);
            _pieces.Add(first);
            _pieces.Add(second);

            source.gameObject.SetActive(false);

            // 최초 원판은 보관하고 생성된 조각만 삭제
            if (source != _piece)
            {
                Destroy(source.gameObject);
            }

            isCut = true;
        }

        if (!isCut)
        {
            return;
        }

        _currentValue = _pieces.Count;

        // 조각수 비교
        CheckPieceCount();
    }

    // 꼭짓점들의 평균 위치를 월드 좌표로 변환해서 반환
    private Vector3 GetWorldCenter(CPizzaPiece piece)
    {
        Vector2 center = Vector2.zero;

        foreach (Vector2 vertex in piece.Vertices)
        {
            center += vertex;
        }

        return piece.transform.TransformPoint(center / piece.Vertices.Count);
    }


    // 현재 조각 수와 목표 조각 수 비교
    private void CheckPieceCount()
    {
        int targetCount = (int)_targetValue;

        if (_pieces.Count < targetCount)
        {
            return;
        }

        if (_pieces.Count > targetCount)
        {
            LossGame();
            return;
        }

        CheckPieceArea();
    }

    // 목표 면적을 기준으로 최대.최소 조각의 차이 비교
    private void CheckPieceArea()
    {
        float minArea = float.MaxValue;
        float maxArea = 0f;

        // 면적 갱신
        foreach (CPizzaPiece piece in _pieces)
        {
            minArea = Mathf.Min(minArea, piece.Area);
            maxArea = Mathf.Max(maxArea, piece.Area);
        }

        float targetArea = _totalArea / _targetValue;               // 목표 면적
        float differenceRate = (maxArea - minArea) / targetArea;    // 차이 비율

        if (differenceRate >= _allowedDifference)
        {
            LossGame();
            // ※ TODO : Test
            Debug.Log($"패배 {differenceRate}");
        }
        else
        {
            WinGame();
            // ※ TODO : Test
            Debug.Log($"승리 {differenceRate}");
        }
    }

    // 생성된 조각 삭제 및 최초 원판 비활성화
    private void ClearPieces()
    {
        foreach (CPizzaPiece piece in _pieces)
        {
            if (piece == null)
            {
                continue;
            }

            piece.gameObject.SetActive(false);

            if (piece != _piece)
            {
                Destroy(piece.gameObject);
            }
        }

        _pieces.Clear();
        _piece.gameObject.SetActive(false);
    }

}