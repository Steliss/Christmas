using UnityEngine;

public class CClickDragTest : MonoBehaviour, IMouseClick, IMouseDrag
{
    [SerializeField] private SpriteRenderer _renderer;
    private Vector2 _offset; // 오브젝트의 중심을 클릭 위치로 이동시킬 오프셋

    public void OnClick(Vector2 worldPos)
    {
        _renderer.color = Random.ColorHSV();
    }

    public void OnDragStart(Vector2 worldPos)
    {
        _offset = (Vector2)transform.position - worldPos;
    }

    public void OnDrag(Vector2 worldPos)
    {
        Vector2 position = worldPos + _offset;

        transform.position = new Vector3(position.x, position.y, transform.position.z);
    }

    public void OnDragEnd(Vector2 worldPos)
    {

    }

    public void OnDragCancel()
    {

    }
}