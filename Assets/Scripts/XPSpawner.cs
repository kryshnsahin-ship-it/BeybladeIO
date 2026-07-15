using UnityEngine;

public class XPSpawner : MonoBehaviour
{
    public static XPSpawner Instance;

    public GameObject xpParticlePrefab;
    public int spawnCount = 70;
    public float arenaRadius = 28f;

    [Header("Merkez Yoðunluðu (yüksek deðer = merkeze daha sýkýþýk daðýlým)")]
    [Range(1f, 3f)]
    public float centerBias = 1.6f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        GameObject particle = Instantiate(xpParticlePrefab, RandomPosition(), Quaternion.identity);
        XPParticle xp = particle.GetComponent<XPParticle>();
        if (xp != null)
        {
            xp.MarkAsMapParticle();
        }
    }

    Vector2 RandomPosition()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float r = Mathf.Pow(Random.value, centerBias) * arenaRadius;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
    }

    public void RequestReplacement()
    {
        SpawnOne();
    }
}