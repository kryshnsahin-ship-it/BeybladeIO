using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class XPParticle : MonoBehaviour
{
    public float xpValue = 1f;
    public float boostEnergyPerParticle = 4f;
    public float arenaRadius = 29f;

    private GameObject ignoredOwner;
    private float immuneUntil;
    private bool isMapParticle = false;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 pos = transform.position;
        if (pos.magnitude > arenaRadius)
        {
            transform.position = pos.normalized * arenaRadius;
            rb.linearVelocity = Vector2.zero; // sınıra ulaştı, orada dursun, dışarı taşmasın
        }
    }

    public void SetOwnerImmunity(GameObject owner, float immunityDuration)
    {
        ignoredOwner = owner;
        immuneUntil = Time.time + immunityDuration;
    }

    public void MarkAsMapParticle()
    {
        isMapParticle = true;
    }

    public void Launch(Vector2 direction, float force)
    {
        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * force;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;

        bool isOwnerStillImmune = (ignoredOwner != null && other.gameObject == ignoredOwner && Time.time < immuneUntil);
        if (isOwnerStillImmune) return;

        PlayerProgression progression = other.GetComponent<PlayerProgression>();
        if (progression == null) return;

        progression.AddXP(xpValue);

        BoostSystem boost = other.GetComponent<BoostSystem>();
        if (boost != null)
        {
            boost.AddEnergy(boostEnergyPerParticle);
        }

        if (isMapParticle && XPSpawner.Instance != null)
        {
            XPSpawner.Instance.RequestReplacement();
        }

        Destroy(gameObject);
    }
}