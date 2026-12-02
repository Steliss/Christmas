using UnityEngine;

/// <summary>
/// 클릭이 필요한 오브젝트에 인터페이스를 붙여서 사용
/// </summary>
public interface IMouseClick
{
    void OnClick(Vector2 worldPos);
}

/// <summary>
/// 위치 상관없이 클릭이 필요할 시 인터페이스 사용
/// </summary>
public interface IMouseGlobalClick
{
    void OnGlobalClick(Vector2 worldPos);
}

/// <summary>
/// 드래그가 필요할 시 인터페이스 사용
/// 드래그 시작, 중, 끝, 취소에 대한 함수 구현 필요
/// </summary>
public interface IMouseDrag
{
    void OnDragStart(Vector2 worldPos);

    void OnDrag(Vector2 worldPos);

    void OnDragEnd(Vector2 worldPos);

    void OnDragCancel();
}