using UnityEngine;

// 작업량만 계산 
public class CCleanDogTool : CCleanTool
{
    [Header("작업관련")]
    [SerializeField] private CCleanSurface _target;
    [SerializeField] private float _cleanPower = 1f;

    private bool _canDrag;
    protected override bool CanDrag => _canDrag && _target != null && _target.IsInitialized;


    /// <summary>
    /// 조작여부 켜고 끄기 
    /// </summary>
    /// <param name="canDrag"></param>
    public void SetCanDrag(bool canDrag)
    {
        _canDrag = canDrag;

        if (!_canDrag)
        {
            OnDragCancel();
        }
    }

    /// <summary>
    /// 작업 대상 바꾸기 // 그릇닦기
    /// </summary>
    /// <param name="target"></param>
    public void SetTarget(CCleanSurface target)
    {
        OnDragCancel();
        _target = target;
    }

    // 작업량 전달 
    protected override void ApplyWork(Vector2 previousPos, Vector2 currentPos, float radius)
    {
        float amount = _cleanPower * Time.deltaTime;
        _target.Clean(previousPos, currentPos, radius, amount);
    }
}
