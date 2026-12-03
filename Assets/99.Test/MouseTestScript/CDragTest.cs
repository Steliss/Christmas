using UnityEngine;

public class CDragTest : MonoBehaviour, IMouseDrag
{
    private Vector2 _offset;  // 오브젝트의 중심을 클릭 위치로 이동시킬 오프셋

    public void OnDragStart(Vector2 worldPosition)
    {
        _offset = (Vector2)transform.position - worldPosition;
    }

    public void OnDrag(Vector2 worldPosition)
    {
        Vector2 position = worldPosition + _offset;

        // 기존 Z 위치 유지
        transform.position = new Vector3(position.x, position.y, transform.position.z);
    }

    public void OnDragEnd(Vector2 worldPosition)
    {

    }

    public void OnDragCancel()
    {

    }
}