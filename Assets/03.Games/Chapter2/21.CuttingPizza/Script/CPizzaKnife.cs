using UnityEngine;
using UnityEngine.InputSystem;

public class CPizzaKnife : MonoBehaviour
{
    [SerializeField] private Camera _cam;
    [SerializeField] private float _worldZ = 0.2f;
    [SerializeField] private Vector2 _offset;

    private void Awake()
    {
        if (_cam == null)
        {
            _cam = Camera.main;
        }
    }

    private void Update()
    {
        if (MiniGamePause.IsPaused)
            return;

        if (_cam == null || Mouse.current == null)
        {
            Debug.Log("카메라 혹은 마우스 없음");
            return;
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = _cam.ScreenPointToRay(mousePos);
        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, _worldZ));

        // 마우스 좌표를 월드 좌표 변환
        plane.Raycast(ray, out float distance);
        Vector3 Pos = ray.GetPoint(distance);

        Pos.x += _offset.x;
        Pos.y += _offset.y;

        transform.position = Pos;
    }
}