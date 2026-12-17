using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CSmoke : MonoBehaviour, IMouseDrag
{
    [SerializeField, Min(0f)] private float _riseSpeed = 1f;
    [SerializeField] private float _returnY = 6f;

    private bool _isDragging;
    private bool _hasDragOffset;
    private Vector2 _dragOffset;

    private bool _isDespawning;

    public event Action<CSmoke> Despawning;

    private void OnDisable()
    {
        ResetDrag();
    }

    private void Update()
    {
        if (_isDragging)
        {
            return;
        }

        transform.position += Vector3.up * (_riseSpeed * Time.deltaTime);

        if (transform.position.y >= _returnY)
        {
            float spawnX = UnityEngine.Random.Range(1, 8);
            transform.position = new Vector2(spawnX, -6f);
        }
    }

    public void OnDragStart(Vector2 worldPos)
    {
        _isDragging = true;
        _hasDragOffset = false;
    }

    public void OnDrag(Vector2 worldPos)
    {
        if (_isDragging)
        {
            MoveWithPointer(worldPos);
        }
    }

    public void OnDragEnd(Vector2 worldPos)
    {
        if (!_isDragging)
        {
            return;
        }

        MoveWithPointer(worldPos);
        ResetDrag();
    }

    public void OnDragCancel()
    {
        ResetDrag();
    }

    private void ResetDrag()
    {
        _isDragging = false;
        _hasDragOffset = false;
    }

    /// <summary>
    /// 연기에 파괴
    /// </summary>
    public void Despawn()
    {
        if (_isDespawning)
        {
            return;
        }

        _isDespawning = true;

        gameObject.SetActive(false);
        Despawning?.Invoke(this);
        Destroy(gameObject);
    }


    private void MoveWithPointer(Vector2 worldPos)
    {
        if (!_hasDragOffset)
        {
            _dragOffset = (Vector2)transform.position - worldPos;
            _hasDragOffset = true;
        }

        Vector2 nextPos = worldPos + _dragOffset;

        transform.position = new Vector3(nextPos.x, nextPos.y,transform.position.z);
    }

}