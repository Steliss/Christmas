using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class CCircleColliderGizmo : MonoBehaviour
{
    [SerializeField] private Color _color = Color.green;

    private const int SegmentCount = 48;

    private void OnDrawGizmos()
    {
        if (!TryGetComponent(out CircleCollider2D circle))
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        Gizmos.matrix = circle.transform.localToWorldMatrix;
        Gizmos.color = _color;

        Vector2 center = circle.offset;
        float radius = circle.radius;
        float angleStep = 2f * Mathf.PI / SegmentCount;

        Vector2 previousPoint = center + Vector2.right * radius;

        for (int i = 1; i <= SegmentCount; i++)
        {
            float angle = angleStep * i;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 nextPoint = center + direction * radius;

            Gizmos.DrawLine(previousPoint, nextPoint);
            previousPoint = nextPoint;
        }

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}