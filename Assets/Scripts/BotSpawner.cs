using UnityEngine;

public class BotSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    public int botCount = 6;
    public float spawnRingRadius = 14f;

    void Start()
    {
        for (int i = 0; i < botCount; i++)
        {
            SpawnBot(i);
        }
    }

    void SpawnBot(int index)
    {
        float angle = (360f / botCount) * index;
        Vector2 spawnPos = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ) * spawnRingRadius;

        // Her bot rastgele bir yöne bakarak doðsun, hepsi ayný rotayý izlemesin
        float randomFacing = Random.Range(0f, 360f);
        Quaternion randomRotation = Quaternion.Euler(0f, 0f, randomFacing);

        GameObject bot = Instantiate(playerPrefab, spawnPos, randomRotation);
        bot.name = "Bot " + (index + 1);
        bot.AddComponent<BotAI>();
    }
}