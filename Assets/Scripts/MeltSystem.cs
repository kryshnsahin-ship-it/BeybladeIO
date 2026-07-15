using UnityEngine;

public class MeltSystem : MonoBehaviour
{
    public float meltTickInterval = 0.25f;
    public GameObject xpParticlePrefab;
    public int particlesPerTick = 3;
    public float scatterForce = 4f;
    public float ownerImmunityDuration = 1.5f;

    private PlayerProgression progression;
    private PlayerRespawnHandler respawnHandler;
    private float meltTimer;

    void Awake()
    {
        progression = GetComponent<PlayerProgression>();
        respawnHandler = GetComponent<PlayerRespawnHandler>();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.isTrigger) return; // rakibin fiziksel gövdesini say, onun algýlayýcýsýný deðil
        if (!other.CompareTag("Player")) return;

        PlayerProgression otherProgression = other.GetComponent<PlayerProgression>();
        if (otherProgression == null) return;

        if (progression.currentSides < otherProgression.currentSides)
        {
            meltTimer += Time.deltaTime;
            if (meltTimer >= meltTickInterval)
            {
                meltTimer = 0f;
                LoseSide();
            }
        }
        else
        {
            meltTimer = 0f;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (!other.CompareTag("Player")) return;
        meltTimer = 0f;
    }

    void LoseSide()
    {
        if (progression.currentSides <= 3)
        {
            respawnHandler.Die();
            return;
        }

        progression.RemoveOneSide();
        ScatterParticles();
    }

    void ScatterParticles()
    {
        if (xpParticlePrefab == null) return;

        for (int i = 0; i < particlesPerTick; i++)
        {
            float angle = Random.Range(0f, 360f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Vector2 spawnPos = (Vector2)transform.position + direction * 0.3f;

            GameObject particle = Instantiate(xpParticlePrefab, spawnPos, Quaternion.identity);
            XPParticle xp = particle.GetComponent<XPParticle>();
            if (xp != null)
            {
                xp.SetOwnerImmunity(gameObject, ownerImmunityDuration);
                xp.Launch(direction, scatterForce);
            }
        }
    }
}