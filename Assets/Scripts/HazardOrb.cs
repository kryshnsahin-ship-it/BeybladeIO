using UnityEngine;

public class HazardOrb : MonoBehaviour
{
    public GameObject xpParticlePrefab;
    public int scatterParticleCount = 5;
    public float scatterForce = 4f;
    public float ownerImmunityDuration = 1.5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return; // sadece oyuncunun fiziksel gövdesiyle etkileþsin

        PlayerProgression progression = other.GetComponent<PlayerProgression>();
        if (progression == null) return;

        PlayerRespawnHandler respawnHandler = other.GetComponent<PlayerRespawnHandler>();

        if (progression.currentSides <= 3)
        {
            if (respawnHandler != null) respawnHandler.Die();
        }
        else
        {
            progression.RemoveOneSide();
            ScatterParticles(other.gameObject);
        }

        if (HazardSpawner.Instance != null)
        {
            HazardSpawner.Instance.RequestReplacement();
        }

        Destroy(gameObject);
    }

    void ScatterParticles(GameObject owner)
    {
        if (xpParticlePrefab == null) return;

        for (int i = 0; i < scatterParticleCount; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Vector2 spawnPos = (Vector2)transform.position + direction * 0.3f;

            GameObject particle = Instantiate(xpParticlePrefab, spawnPos, Quaternion.identity);
            XPParticle xp = particle.GetComponent<XPParticle>();
            if (xp != null)
            {
                xp.SetOwnerImmunity(owner, ownerImmunityDuration);
                xp.Launch(direction, scatterForce);
            }
        }
    }
}