using UnityEngine;

public class CBrainDoorMove : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private float _moveSpeed = 1f;

    [SerializeField] private GameObject _startPosition;
    #endregion



    private void Update()
    {
        transform.position += Vector3.down * _moveSpeed * Time.deltaTime;
    }

    public void ResetPosition()
    {
        gameObject.transform.position = _startPosition.transform.position;
    }
}