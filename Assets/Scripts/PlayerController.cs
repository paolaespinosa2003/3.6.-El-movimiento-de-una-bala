using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;
    public float fireRate = 0.25f;
    private float fireCooldown = 0f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = 0;

        // animations
        animator.SetFloat("Speed", Mathf.Abs(movement.x));

        if (movement.x > 0.01f) spriteRenderer.flipX = false;
        else if (movement.x < -0.01f) spriteRenderer.flipX = true;

        // Shooting
        fireCooldown -= Time.deltaTime;
        if (Input.GetButton("Fire1") && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = fireRate;
            animator.SetTrigger("Shoot");
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        GameObject b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D brb = b.GetComponent<Rigidbody2D>();
        if (brb != null)
        {
            float dir = spriteRenderer.flipX ? -1f : 1f;
            brb.velocity = new Vector2(dir * bulletSpeed, brb.velocity.y);
        }
    }
}
