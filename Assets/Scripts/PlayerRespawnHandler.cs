using UnityEngine;
using System.Collections;

public class PlayerRespawnHandler : MonoBehaviour
{
    public float arenaRadius = 26f;
    public float deathFreezeDuration = 0.8f;
    public GameObject xpParticlePrefab;
    public int deathParticleBurst = 8;
    public float deathBurstForce = 5f;
    public float ownerImmunityDuration = 1.5f;

    private PlayerProgression progression;
    private PlayerController controller;
    private MeltSystem meltSystem;
    private Rigidbody2D rb;

    void Awake()
    {
        progression = GetComponent<PlayerProgression>();
        controller = GetComponent<PlayerController>();
        meltSystem = GetComponent<MeltSystem>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Die()
    {
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        controller.enabled = false;
        meltSystem.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        for (int i = 0; i < deathParticleBurst; i++)
        {
            if (xpParticlePrefab == null) continue;

            float angle = (360f / deathParticleBurst) * i;
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Vector2 spawnPos = (Vector2)transform.position + direction * 0.3f;

            GameObject particle = Instantiate(xpParticlePrefab, spawnPos, Quaternion.identity);
            XPParticle xp = particle.GetComponent<XPParticle>();
            if (xp != null)
            {
                xp.SetOwnerImmunity(gameObject, ownerImmunityDuration);
                xp.Launch(direction, deathBurstForce);
            }
        }

        yield return new WaitForSeconds(deathFreezeDuration);

        Respawn();

        rb.simulated = true;
        controller.enabled = true;
        meltSystem.enabled = true;
    }

    public void Respawn()
    {
        progression.ResetProgress();

        Vector2 randomPos = Random.insideUnitCircle * arenaRadius;
        transform.position = randomPos;
        rb.linearVelocity = Vector2.zero;
    }
}