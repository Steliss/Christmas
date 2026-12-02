using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CBoxColliderGizmo : MonoBehaviour
{
    [SerializeField] private Color _color = Color.green;

    private void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        // 기존 설정 저장
        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        // 로컬 좌표 기준으로 그려 회전과 크기도 반영
        Gizmos.matrix = box.transform.localToWorldMatrix;
        Gizmos.color = _color;

        Gizmos.DrawWireCube(box.offset, box.size);

        // 기존 설정 복구
        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}