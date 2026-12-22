using UnityEngine;

// 조각은 마우스 이벤트와 잡은 지점의 오프셋만 처리한다.
public interface IPuzzleDropTarget72
{
    void Preview(Vector2 center);
    void Drop(int index, Vector2 center);
    void Cancel(int index);
}

[RequireComponent(typeof(BoxCollider2D))]
public sealed class CPuzzlePiece72 : MonoBehaviour, IMouseDrag
{
    IPuzzleDropTarget72 _target;
    RectTransform _rect;
    BoxCollider2D _hit;
    int _index;
    bool _dragging;
    Vector2 _offset;

    public void Bind(int index, IPuzzleDropTarget72 target)
    {
        _index = index;
        _target = target;
        _rect = (RectTransform)transform;
        _hit = GetComponent<BoxCollider2D>();
        _hit.isTrigger = true;
    }

    public void Arrange(Vector2 position, Vector2 size, bool movable)
    {
        _dragging = false;
        _rect.anchoredPosition = position;
        _rect.sizeDelta = _hit.size = size;
        _hit.enabled = movable;
    }

    Vector2 LocalPoint(Vector2 worldPos) => _rect.parent.InverseTransformPoint(worldPos);

    public void OnDragStart(Vector2 worldPos)
    {
        if (!_hit.enabled) return;
        _dragging = true;
        _offset = _rect.anchoredPosition - LocalPoint(worldPos);
        _rect.SetAsLastSibling();
    }

    public void OnDrag(Vector2 worldPos)
    {
        if (!_dragging) return;
        _rect.anchoredPosition = LocalPoint(worldPos) + _offset;
        _target.Preview(_rect.anchoredPosition);
    }

    public void OnDragEnd(Vector2 worldPos)
    {
        if (!_dragging) return;
        _dragging = false;
        _target.Drop(_index, LocalPoint(worldPos) + _offset);
    }

    public void OnDragCancel()
    {
        if (!_dragging) return;
        _dragging = false;
        _target.Cancel(_index);
    }

    void OnDisable() => OnDragCancel();

    void OnApplicationFocus(bool focused)
    {
        if (!focused) OnDragCancel();
    }
}
