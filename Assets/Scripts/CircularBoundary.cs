using UnityEngine;

public class CircularBoundary : MonoBehaviour
{
    public float arenaRadius = 30f;
    public float speedPenaltyOnBounce = 0.6f;
    public float steeringLockDuration = 0.35f;

    [Header("Duvar Cezas� (partik�l sa�ma + k���lme)")]
    public GameObject xpParticlePrefab;
    public int wallPenaltyParticleCount = 2;
    public float wallScatterForce = 3f;
    public float ownerImmunityDuration = 1.5f;
    public float bounceCooldown = 0.4f;

    private Rigidbody2D rb;
    private PlayerController controller;
    private PlayerProgression progression;
    private CircleCollider2D selfCollider;
    private float cooldownTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        progression = GetComponent<PlayerProgression>();
        selfCollider = GetComponent<CircleCollider2D>(); // ilk eklenen (fiziksel) collider
    }

    void FixedUpdate()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.fixedDeltaTime;

        Vector2 pos = transform.position;
        float effectiveRadius = arenaRadius - selfCollider.radius;
        float distFromCenter = pos.magnitude;

        if (distFromCenter > effectiveRadius)
        {
            Vector2 inwardNormal = -pos.normalized;

            transform.position = pos.normalized * effectiveRadius;

            Vector2 reflectedVelocity = Vector2.Reflect(rb.linearVelocity, inwardNormal);
            rb.linearVelocity = reflectedVelocity;

            if (reflectedVelocity.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(reflectedVelocity.y, reflectedVelocity.x) * Mathf.Rad2Deg - 90f;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            controller.ApplySpeedPenalty(speedPenaltyOnBounce);
            controller.LockSteering(steeringLockDuration);

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = bounceCooldown;
                ApplyWallPenalty();
            }
        }
    }

    void ApplyWallPenalty()
    {
        if (progression.currentSides <= 3) return; // en alt s�n�rda ekstra ceza yok

        progression.RemoveOneSide();

        if (xpParticlePrefab == null) return;

        for (int i = 0; i < wallPenaltyParticleCount; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Vector2 spawnPos = (Vector2)transform.position + direction * 0.3f;

            GameObject particle = Instantiate(xpParticlePrefab, spawnPos, Quaternion.identity);
            XPParticle xp = particle.GetComponent<XPParticle>();
            if (xp != null)
            {
                xp.SetOwnerImmunity(gameObject, ownerImmunityDuration);
                xp.Launch(direction, wallScatterForce);
            }
        }
    }
}