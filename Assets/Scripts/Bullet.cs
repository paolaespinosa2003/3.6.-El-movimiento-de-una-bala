using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header("Life")]
    public float lifeTime = 5f;

    [Header("Physics")]
    public float gravityScale = 0f; // set >0 to simulate arc
    public float initialVerticalVelocity = 0f; // optional upward throw

    void Awake()
    {
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = gravityScale;
            if (Mathf.Abs(initialVerticalVelocity) > 0.001f)
            {
                rb.velocity = new Vector2(rb.velocity.x, initialVerticalVelocity);
            }
        }
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        // simple behaviour: destroy on first collision
        Destroy(gameObject);
    }
}
