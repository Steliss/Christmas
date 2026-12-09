using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class CPolygonColliderGizmo : MonoBehaviour
{
    [SerializeField] private Color _color = Color.green;

    private void OnDrawGizmos()
    {
        PolygonCollider2D polygon = GetComponent<PolygonCollider2D>();

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        Gizmos.matrix = polygon.transform.localToWorldMatrix;
        Gizmos.color = _color;

        Vector2 offset = polygon.offset;
        for (int pathIndex = 0; pathIndex < polygon.pathCount; pathIndex++)
        {
            Vector2[] points = polygon.GetPath(pathIndex);
            if (points.Length < 2)
            {
                continue;
            }

            Vector2 previousPoint = points[points.Length - 1] + offset;
            foreach (Vector2 point in points)
            {
                Vector2 currentPoint = point + offset;
                Gizmos.DrawLine(previousPoint, currentPoint);
                previousPoint = currentPoint;
            }
        }

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}
