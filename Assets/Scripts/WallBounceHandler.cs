using UnityEngine;

public class WallBounceHandler : MonoBehaviour
{
    public float bounceSpeedPenalty = 0.6f;
    public float steeringLockDuration = 0.35f;

    private Rigidbody2D rb;
    private PlayerController controller;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Wall")) return;

        // ÖNEMLİ: rb.velocity yerine transform.up kullanıyoruz.
        // Çünkü Unity fizik motoru, bu callback çalışmadan önce
        // rb.velocity'yi zaten "duvara sürtünen" hale getirmiş oluyor.
        // transform.up ise bizim kontrolümüzde, hep gerçek niyet yönünü tutuyor.
        Vector2 incomingDir = transform.up;
        Vector2 normal = collision.GetContact(0).normal;

        Vector2 reflectedDir = Vector2.Reflect(incomingDir, normal).normalized;

        float angle = Mathf.Atan2(reflectedDir.y, reflectedDir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        controller.ApplySpeedPenalty(bounceSpeedPenalty);
        controller.LockSteering(steeringLockDuration);
    }
}