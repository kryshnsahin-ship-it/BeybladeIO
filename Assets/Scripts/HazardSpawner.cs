using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    public static HazardSpawner Instance;

    public GameObject hazardPrefab;
    public int hazardCount = 6;
    public float arenaRadius = 24f;

    [Range(1f, 3f)]
    public float centerBias = 1.3f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        for (int i = 0; i < hazardCount; i++)
        {
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        Instantiate(hazardPrefab, RandomPosition(), Quaternion.identity);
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