using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public sealed class TennisBallBounce : MonoBehaviour
{
    [SerializeField] private string floorTag = "Floor";
    [SerializeField, Min(0f)] private float bounceVelocity;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(floorTag))
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                Vector2 velocity = body.velocity;
                velocity.y = bounceVelocity;
                body.velocity = velocity;
                return;
            }
        }
    }
}