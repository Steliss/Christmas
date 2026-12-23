using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CBrushDogTool : CCleanTool
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Collider2D _Col;
    [SerializeField] private LayerMask _furLayer;
    [SerializeField] private bool _canDrag = true;

    private readonly List<Collider2D> _hits = new List<Collider2D>();

    protected override bool CanDrag => isActiveAndEnabled && _canDrag;
    protected override bool ApplyWorkOnRelease => true;


    // 툴이 마우스를 따라다니게
    private void Update()
    {
        if (CPauseMenu.IsPaused)
            return;

        Mouse mouse = Mouse.current;

        if (mouse == null || _camera == null || !Application.isFocused)
        {
            return;
        }

        // 마우스 위치 -> 월드 전환 -> 툴에 적용
        Vector3 screenPosition = mouse.position.ReadValue();
        screenPosition.z = _camera.WorldToScreenPoint(transform.position).z;
        transform.position = _camera.ScreenToWorldPoint(screenPosition);
    }


    public void SetCanDrag(bool canDrag)
    {
        _canDrag = canDrag;

        if (!_canDrag)
        {
            OnDragCancel();
        }
    }


    protected override void ApplyWork(Vector2 previousPosition, Vector2 currentPosition, float radius)
    {
        if (_Col == null || !_Col.isActiveAndEnabled || (currentPosition - previousPosition).sqrMagnitude <= 0f)
        {
            return;
        }

        ContactFilter2D filter = new ContactFilter2D { useTriggers = true };

        // 스크립트에서 바뀐 2D Transform을 물리엔진에 반영 
        Physics2D.SyncTransforms();
        int hitCount = _Col.OverlapCollider(filter, _hits);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = _hits[i];

            if (hit == null)
            {
                continue;
            }

            CBrushDogPiece fur = hit.GetComponentInParent<CBrushDogPiece>();
            if (fur != null)
            {
                fur.Cut();
            }
        }
    }
}
