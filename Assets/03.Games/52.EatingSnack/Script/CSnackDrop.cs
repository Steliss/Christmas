using System.Collections;
using UnityEngine;

public class CSnackDrop : MonoBehaviour
{
    #region 인스펙터

    [SerializeField] private float _minDelay = 0f;
    [SerializeField] private float _maxDelay = 1f;

    [SerializeField] private float _minSpeed = 2f;
    [SerializeField] private float _maxSpeed = 5f;

    #endregion

    #region 내부 변수

    private float _dropSpeed;
    private bool _isDropping;
    private Coroutine _dropCoroutine;

    #endregion


    private void OnEnable()
    {
        _isDropping = false;

        _dropSpeed = Random.Range(_minSpeed, _maxSpeed);

        _dropCoroutine = StartCoroutine(DropDelay());
    }


    private IEnumerator DropDelay()
    {
        float delay = Random.Range(_minDelay, _maxDelay);

        yield return new WaitForSeconds(delay);

        _isDropping = true;
        _dropCoroutine = null;
    }


    private void Update()
    {
        if (!_isDropping)
        {
            return;
        }

        transform.position += Vector3.down * _dropSpeed * Time.deltaTime;
    }


    private void OnDisable()
    {
        _isDropping = false;

        if (_dropCoroutine != null)
        {
            StopCoroutine(_dropCoroutine);
            _dropCoroutine = null;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.SetActive(false);
    }
}