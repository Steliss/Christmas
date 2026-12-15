using UnityEngine;

public class CDirtyClean : MonoBehaviour, IMouseDrag
{
    [Header("청소 대상")]
    [SerializeField] private CDirtySurface _target;

    [Header("닦기 설정")]
    [SerializeField] private Transform _cleanPoint;

    [Min(0.01f)]
    [SerializeField] private float _cleanRadius = 0.3f;

    [SerializeField] private bool _canClean = true;

    private bool _isDragging;
    private Vector2 _dragOffset;
    private Vector2 _previousCleanPosition;

    // 행주 중간 위치 저장 변수 // 저장된 변수가 없을시 기본 위치로
    private Vector2 CleanPosition => _cleanPoint != null ? (Vector2)_cleanPoint.position : (Vector2)transform.position;

    private void OnDisable()
    {
        OnDragCancel();
    }

    public void SetTarget(CDirtySurface target)
    {
        OnDragCancel();
        _target = target;
    }

    public void SetCanClean(bool canClean)
    {
        _canClean = canClean;

        if (!canClean)
        {
            OnDragCancel();
        }
    }

    public void OnDragStart(Vector2 worldPosition)
    {
        if (!_canClean || _target == null)
        {
            return;
        }

        _isDragging = true;

        _dragOffset = (Vector2)transform.position - worldPosition;

        _previousCleanPosition = CleanPosition;
    }

    public void OnDrag(Vector2 worldPosition)
    {
        if (!_isDragging)
        {
            return;
        }

        if (!_canClean || _target == null)
        {
            OnDragCancel();
            return;
        }

        MoveAndClean(worldPosition);
    }

    public void OnDragEnd(Vector2 worldPosition)
    {
        if (!_isDragging)
        {
            return;
        }

        if (_canClean && _target != null)
        {
            MoveAndClean(worldPosition);
        }

        OnDragCancel();
    }

    public void OnDragCancel()
    {
        _isDragging = false;
    }

    // 행주를 이용한 닦기
    private void MoveAndClean(Vector2 worldPosition)
    {
        // 처음 잡은 위치 기억
        Vector2 nextPosition = worldPosition + _dragOffset;

        // 행주의 위치변화
        Vector3 position = transform.position;
        position.x = nextPosition.x;
        position.y = nextPosition.y;

        transform.position = position;

        // 이동이 끝난후 실제 좌표를 가져옴 
        Vector2 currentCleanPosition = CleanPosition;

        // 움직인 범위만큼 닦기 요청
        _target.Clean(_previousCleanPosition, currentCleanPosition, _cleanRadius);

        // 행주 위치값 변경
        _previousCleanPosition = currentCleanPosition;
    }
}