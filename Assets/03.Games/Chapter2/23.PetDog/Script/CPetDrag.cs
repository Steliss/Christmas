using System;
using UnityEngine;

public enum ECondition
{
    None = 0,
    True,
    False
}


public class CPetDrag : MonoBehaviour, IMouseDrag
{
    [Header("콜라이더")]
    [SerializeField] private Collider2D _petCol;

    [Header("쓰다듬기 속도 (월드 유닛 / 초)")]
    [SerializeField] private float _minPettingSpeed = 0.05f;
    [SerializeField] private float _maxPettingSpeed = 5f;

    private bool _canPet; // 동작 컨트롤
    private bool _isDragging;

    private Vector2 _previousPos;
    private float _previousTime;

    public event Action<float> OnPetting;
    public event Action<ECondition, Vector2> OnEmotion;

    private void OnDisable()
    {
        _canPet = false;
        ResetDrag();
    }

    // 외부 변경 함수
    public void SetCanPet(bool canPet)
    {
        _canPet = canPet;

        if (!_canPet)
        {
            ResetDrag();
        }
    }

    #region 드래그 관련
    public void OnDragStart(Vector2 worldPos)
    {
        if(_petCol == null)
        {
            Debug.LogWarning("콜라이더 없음");
            return;
        }

        if (!_canPet)
        {
            return;
        }

        // 콜라이더 안에 좌표가 있는지 확인
        if (!_petCol.OverlapPoint(worldPos))
        {
            return;
        }

        _isDragging = true;

        // 비교할 위치와 시간 저장
        _previousPos = worldPos;
        _previousTime = Time.time;
    }

    public void OnDrag(Vector2 worldPos)
    {
        if (!_canPet || !_isDragging)
        {
            return;
        }

        CheckPetDrag(worldPos);
    }

    public void OnDragEnd(Vector2 worldPos)
    {
        // 마지막 이동도 판정하되 같은 시각에 전달된 입력은 제외
        if (_canPet && _isDragging)
        {
            CheckPetDrag(worldPos);
        }

        ResetDrag();
    }

    public void OnDragCancel()
    {
        ResetDrag();
    }

    #endregion

    // 쓰다듬기 판정
    private void CheckPetDrag(Vector2 worldPos)
    {
        bool isInside = _petCol != null && _petCol.OverlapPoint(worldPos);

        if (!isInside)
        {
            ResetDrag();
            return;
        }

        float time = Time.time - _previousTime;

        if (time <= 0f)
        {
            return;
        }

        float distance = Vector2.Distance(_previousPos, worldPos);
        float speed = distance / time;

        bool isMoving = speed > _minPettingSpeed;
        bool isGood = speed <= _maxPettingSpeed;

        _previousPos = worldPos;
        _previousTime = Time.time;

        if (!isMoving)
        {
            OnEmotion?.Invoke(ECondition.None, worldPos);
            return;
        }

        ECondition condition = isGood ? ECondition.True : ECondition.False;

        OnEmotion?.Invoke(condition, worldPos);

        if (isGood && _canPet && _isDragging)
        {
            OnPetting?.Invoke(distance);
        }
        else
        {
            OnPetting?.Invoke(-distance);
        }
    }

    // 정보 초기화
    private void ResetDrag()
    {
        _isDragging = false;

        _previousTime = 0f;

        OnEmotion?.Invoke(ECondition.None, _previousPos);

        _previousPos = default;
    }

}