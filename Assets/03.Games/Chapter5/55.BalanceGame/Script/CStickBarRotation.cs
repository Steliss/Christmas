
using UnityEngine;

public class CStickBarRotation : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private float _maxAngle = 25f;
    [SerializeField] private float _rotationDuration = 0.5f;

    #endregion

    #region 내부변수

    private float _nextRotationTime;

    private float _currentAngle;
    private float _startAngle;
    private float _targetAngle;

    private float _elapsedTime;

    #endregion

    private void OnEnable()
    {
        _currentAngle = 0f;
        _startAngle = 0f;
        _targetAngle = 0f;
        _elapsedTime = 0f;

        transform.localRotation = Quaternion.identity;

        _nextRotationTime = Time.time + Random.Range(1f, 2f);
    }

    private void FixedUpdate()
    {
        if (Time.fixedTime >= _nextRotationTime)
        {
            SetTargetAngle();
        }

        RotateBar();
    }

    private void SetTargetAngle()
    {
        float angle = Random.Range(10f, 20f);
        float direction = Random.value < 0.51f ? -1f : 1f;

        _startAngle = _currentAngle;

        _targetAngle = Mathf.Clamp(_currentAngle + angle * direction, -_maxAngle, _maxAngle);

        _elapsedTime = 0f;

        _nextRotationTime = Time.fixedTime + Random.Range(2f, 4f);
    }

    private void RotateBar()
    {
        _elapsedTime += Time.fixedDeltaTime;

        float t = Mathf.Clamp01(_elapsedTime / _rotationDuration);

        _currentAngle = Mathf.Lerp(_startAngle, _targetAngle, t);

        transform.localRotation = Quaternion.Euler(0f, 0f, _currentAngle);
    }
}
