using UnityEngine;

// 닦기에 대한 드래그 상속 클래스 // 이동과 경로 계산 
public abstract class CCleanTool : MonoBehaviour, IMouseDrag
{
    [Header("작업 설정")]
    [SerializeField] private Transform _cleanPoint;
    [SerializeField, Min(0.01f)] private float _cleanRadius = 0.3f;

    private bool _isDragging;
    private Vector2 _dragOffset;
    private Vector2 _previousCleanPos;

    private Vector2 CleanPosition => _cleanPoint != null ? (Vector2)_cleanPoint.position : (Vector2)transform.position; // 작업 반경의 중심 계산

    protected abstract bool CanDrag { get; }

    protected virtual bool ApplyWorkOnRelease => false; // 마지막 경로 처리 여부. 그릇닦기용


    protected virtual void OnDisable()
    {
        OnDragCancel();
    }

    public void OnDragStart(Vector2 worldPos)
    {
        if (!CanDrag)
        {
            return;
        }

        _isDragging = true;
        _dragOffset = (Vector2)transform.position - worldPos;
        _previousCleanPos = CleanPosition;
    }

    public void OnDrag(Vector2 worldPos)
    {
        if (!_isDragging)
        {
            return;
        }

        if (!CanDrag)
        {
            OnDragCancel();
            return;
        }

        MoveTool(worldPos, applyWork: true);
    }

    public void OnDragEnd(Vector2 worldPos)
    {
        if (!_isDragging)
        {
            return;
        }

        if (CanDrag)
        {
            MoveTool(worldPos, ApplyWorkOnRelease);
        }

        OnDragCancel();
    }

    public void OnDragCancel()
    {
        _isDragging = false;
    }

    // 작업 지점이 지나간 경로를 전달
    private void MoveTool(Vector2 worldPos, bool applyWork)
    {
        transform.position = worldPos + _dragOffset;

        Vector2 currentCleanPos = CleanPosition;
        Vector2 previousCleanPos = _previousCleanPos;
        _previousCleanPos = currentCleanPos;

        // 작업이 필요한 호출에서만 경로 전달
        if (applyWork)
        {
            ApplyWork(previousCleanPos, currentCleanPos, _cleanRadius);
        }
    }

    private void OnDrawGizmos()
    {
        if (_cleanPoint == null) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(_cleanPoint.position, _cleanRadius);
        Gizmos.DrawSphere(_cleanPoint.position, 0.05f);
    }

    protected abstract void ApplyWork(Vector2 previousPos, Vector2 currentPos, float radius);
}
