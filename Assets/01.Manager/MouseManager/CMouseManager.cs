using System;
using UnityEngine;
using UnityEngine.InputSystem;


// ※ TODO : 카메라 고정을 생각하고 짠 부분이라 카메라의 이동이 필요할 시 드래그 수정요망

public class CMouseManager : MonoBehaviour
{
    [Header("마우스 입력")]
    [SerializeField] private InputActionReference _point;
    [SerializeField] private InputActionReference _press;

    [Header("드래그 판정 거리")]
    [SerializeField] private float _dragThreshold = 8f;

    [Header("대상 탐색")]
    [SerializeField] private Camera _mainCam;
    [SerializeField] private LayerMask _targetLayer = ~0; // 레이어 지정 여부 


    // 선택한 대상의 인터페이스
    private IMouseClick _clickTarget;
    private IMouseDrag _dragTarget;

    private Vector2 _pointPos; // 화면 기준 커서 좌표
    private Vector2 _pressPos; // 눌렀을시 위치 저장 좌표

    private bool _isDragging;
    private bool _isPressed;

    public event Action<Vector2> GlobalClick; // 글로벌 클릭의 경우 이벤트를 통한 구독 처리


    private void OnEnable()
    {
        _press.action.performed += OnPress;
        _press.action.canceled += OnRelease;

        _point.action.Enable();
        _press.action.Enable();
    }

    private void OnDisable()
    {
        _press.action.performed -= OnPress;
        _press.action.canceled -= OnRelease;

        _press.action.Disable();
        _point.action.Disable();

        MouseReset();
    }

    private void Update()
    {
        _pointPos = _point.action.ReadValue<Vector2>();

        if (!_isPressed)
        {
            return;
        }

        CheckDrag();

        if (_isDragging && IsTargetActive(_dragTarget))
        {
            _dragTarget.OnDrag(ScreenToWorld(_pointPos));
        }
    }

    // 화면 좌표를 월드 좌표 변환 전달
    private Vector2 ScreenToWorld(Vector2 screenPosition)
    {
        Vector3 position = new Vector3(
            screenPosition.x,
            screenPosition.y,
            -_mainCam.transform.position.z
        );

        return _mainCam.ScreenToWorldPoint(position);
    }

    public void CancelCurrentInteraction()
    {
        IMouseDrag drag = _isDragging ? _dragTarget : null;
        MouseReset();

        if (IsTargetActive(drag))
            drag.OnDragCancel();
    }

    // 마우스 조작 상태 초기화 
    private void MouseReset()
    {
        _isPressed = false;
        _isDragging = false;

        _clickTarget = null;
        _dragTarget = null;
    }

    // 버튼을 누를시
    private void OnPress(InputAction.CallbackContext context)
    {
        // 시작 위치 저장
        _pointPos = _point.action.ReadValue<Vector2>();
        _pressPos = _pointPos;

        _isPressed = true;
        _isDragging = false;

        FindTarget(ScreenToWorld(_pressPos));
    }

    // 전달받은 월드위치의 오브젝트에서 클릭과 드래그가 가능한 가장 앞에 있는 오브젝트를 기억
    private void FindTarget(Vector2 worldPosition)
    {
        // 이전에 선택했던 대상 초기화
        _clickTarget = null;
        _dragTarget = null;

        Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition, _targetLayer);

        foreach (Collider2D hit in hits)
        {
            IMouseClick click = hit.GetComponent<IMouseClick>();
            IMouseDrag drag = hit.GetComponent<IMouseDrag>();

            if (click == null && drag == null)
            {
                continue;
            }

            // 같은 오브젝트에서 가져온 인터페이스를 저장
            _clickTarget = click;
            _dragTarget = drag;

            Debug.Log($"선택한 대상: {hit.gameObject.name}");
            return;
        }
    }

    // 오브젝트의 호출 가능 상태 검사
    private bool IsTargetActive(object target)
    {
        return target is MonoBehaviour obj && obj != null && obj.isActiveAndEnabled;
    }

    // 버튼을 놓았을때 처리 함수
    private void OnRelease(InputAction.CallbackContext context)
    {
        _pointPos = _point.action.ReadValue<Vector2>();

        // 드래그 여부 한번 더 체크
        CheckDrag();

        if (_isDragging)
        {
            if (IsTargetActive(_dragTarget))
            {
                _dragTarget.OnDragEnd(ScreenToWorld(_pointPos));
            }
        }
        else
        {
            if (IsTargetActive(_clickTarget))
            {
                _clickTarget.OnClick(ScreenToWorld(_pointPos));
            }
            else
            {
                GlobalClick?.Invoke(ScreenToWorld(_pointPos));
            }
        }

        // 상태 초기화 
        MouseReset();
    }

    // 마우스의 움직임으로 드래그 확정
    private void CheckDrag()
    {
        if (_isDragging)
        {
            return;
        }

        if (Vector2.Distance(_pressPos, _pointPos) < _dragThreshold)
        {
            return;
        }

        _isDragging = true;

        // 마우스 클릭 단계에서 들어가 있음
        if (IsTargetActive(_dragTarget))
        {
            _dragTarget.OnDragStart(ScreenToWorld(_pressPos));
        }
    }
}