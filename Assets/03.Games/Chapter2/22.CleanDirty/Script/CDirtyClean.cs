using UnityEngine;

public class CDirtyClean : CCleanTool
{
    [Header("청소 대상")]
    [SerializeField] private CDirtySurface _target;
    [SerializeField] private bool _canClean = true;

    protected override bool CanDrag => _canClean && _target != null && _target.IsInitialized;

    protected override bool ApplyWorkOnRelease => true;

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

    protected override void ApplyWork(Vector2 previousPosition, Vector2 currentPosition, float radius)
    {
        if (_target != null)
        {
            _target.Clean(previousPosition, currentPosition, radius);
        }
    }

}
