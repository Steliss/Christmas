using System;
using UnityEngine;

public class CBrushDogPiece : MonoBehaviour
{

    [SerializeField] private Collider2D _furCollider;
    [SerializeField, Min(0.01f)] private float _gravity = 12f;
    [SerializeField] private float _groundY = -5f;

    private Vector3 _attachedLocalPosition;
    private Vector3 _fallStartPosition;
    private float _fallTime;
    private bool _isFalling;
    private bool _wasColliderEnabled;

    public bool IsCut { get; private set; }
    public event Action OnLanded;

    private void Awake()
    {
        _attachedLocalPosition = transform.localPosition;

        if (_furCollider == null)
        {
            _furCollider = GetComponentInChildren<Collider2D>(true);
        }
    }

    public void Cut()
    {
        if (IsCut || !isActiveAndEnabled)
        {
            return;
        }

        IsCut = true;
        _isFalling = true;
        _fallStartPosition = transform.position;
        _fallTime = 0f;

        if (_furCollider != null)
        {
            _wasColliderEnabled = _furCollider.enabled;
            _furCollider.enabled = false;
        }
    }

    private void Update()
    {
        if (!_isFalling)
        {
            return;
        }

        _fallTime += Time.deltaTime;

        float distance = 0.5f * _gravity * _fallTime * _fallTime;
        Vector3 position = _fallStartPosition;
        position.y = Mathf.Max(_groundY, _fallStartPosition.y - distance);
        transform.position = position;

        if (position.y <= _groundY)
        {
            _isFalling = false;
            OnLanded?.Invoke();
        }
    }

    public void ResetPiece()
    {
        if (!IsCut)
        {
            return;
        }

        IsCut = false;
        _isFalling = false;
        _fallTime = 0f;
        transform.localPosition = _attachedLocalPosition;

        if (_furCollider != null)
        {
            _furCollider.enabled = _wasColliderEnabled;
        }

        gameObject.SetActive(true);
    }
}
