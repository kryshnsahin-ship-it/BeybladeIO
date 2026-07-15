using UnityEngine;
using System.Collections.Generic;

public class BotAI : MonoBehaviour
{
    [Header("Tarama Hacmi")]
    public float foodDetectionRadius = 40f;
    public float foodRetargetInterval = 1.2f;

    [Header("Tehdit (kendinden büyük = kaç)")]
    public float threatDetectionRadius = 10f;
    public float dangerBoostRadius = 5f;

    [Header("Avlanma (kendinden küçük = fýrsat)")]
    public int huntingUnlockSides = 4;
    public float huntRadius = 12f;
    public float huntBoostRadius = 4f;

    [Header("Büyüdükçe Avlanma Hýrsýnýn Azalmasý (devler artýk tank gibi durur, aktif avlanmaz)")]
    public int calmDownStartSides = 12;

    [Header("Davranýþ Aðýrlýklarý")]
    public float foodWeight = 1f;
    public float huntWeight = 1.6f;
    public float fleeWeight = 2.5f;
    public float separationWeight = 1.3f;

    [Header("Merkeze Doðru Doðal Çekim (sýnýrlarda takýlý kalmayý önler)")]
    public float centerPullWeight = 0.7f;

    [Header("Ayrýlma (birbirine kümelenmeyi önler)")]
    public float separationRadius = 3.5f;

    [Header("Sýnýr Kaçýnma")]
    public float arenaRadius = 30f;
    public float boundaryAvoidStart = 0.8f;

    [Header("Dolaþma (hiç yem yokken)")]
    public float wanderChangeInterval = 2.5f;
    public float wanderMaxTurnAngle = 70f;

    private PlayerController controller;
    private PlayerProgression progression;
    private BoostSystem boostSystem;

    private float wanderTimer;
    private Vector2 wanderDirection;

    private ContactFilter2D scanFilter;
    private List<Collider2D> scanResults = new List<Collider2D>();

    private Transform currentFoodTarget;
    private float foodRetargetTimer;

    private static Dictionary<Transform, BotAI> foodClaims = new Dictionary<Transform, BotAI>();

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        progression = GetComponent<PlayerProgression>();
        boostSystem = GetComponent<BoostSystem>();
        controller.isBotControlled = true;

        MeshRenderer shapeRenderer = GetComponentInChildren<MeshRenderer>();
        if (shapeRenderer != null)
        {
            shapeRenderer.material.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f);
        }

        wanderDirection = transform.up;
        wanderTimer = Random.Range(0f, wanderChangeInterval);

        scanFilter = new ContactFilter2D();
        scanFilter.useTriggers = true;
        scanFilter.useLayerMask = false;
    }

    void OnDestroy()
    {
        ReleaseFoodClaim();
    }

    void Update()
    {
        scanResults.Clear();
        Physics2D.OverlapCircle(transform.position, foodDetectionRadius, scanFilter, scanResults);

        UpdateFoodTarget();

        Transform threat = FindClosestPlayer(wantBigger: true, maxRange: threatDetectionRadius);

        Transform prey = null;
        if (progression.currentSides >= huntingUnlockSides)
        {
            prey = FindClosestPlayer(wantBigger: false, maxRange: huntRadius);
        }

        Vector2 baseDir = (currentFoodTarget != null)
            ? ((Vector2)currentFoodTarget.position - (Vector2)transform.position).normalized
            : UpdateWander();

        Vector2 steering = baseDir * foodWeight;

        if (prey != null)
        {
            float aggression = 1f;
            if (progression.currentSides > calmDownStartSides)
            {
                aggression = 1f - Mathf.InverseLerp(calmDownStartSides, progression.maxSides, progression.currentSides);
            }

            Vector2 huntDir = ((Vector2)prey.position - (Vector2)transform.position).normalized;
            steering += huntDir * huntWeight * aggression;
        }

        if (threat != null)
        {
            Vector2 fleeDir = ((Vector2)transform.position - (Vector2)threat.position).normalized;
            steering += fleeDir * fleeWeight;
        }

        steering += CalculateSeparation() * separationWeight;
        steering += CalculateCenterPull() * centerPullWeight;

        Vector2 finalDir = ClampAgainstBoundary(steering.normalized);
        controller.botInput = finalDir;

        HandleBoost(threat, prey);
    }

    Vector2 CalculateCenterPull()
    {
        Vector2 pos = transform.position;
        float edgeCloseness = Mathf.Clamp01(pos.magnitude / arenaRadius);
        if (pos.sqrMagnitude < 0.01f) return Vector2.zero;
        return -pos.normalized * edgeCloseness;
    }

    void UpdateFoodTarget()
    {
        foodRetargetTimer -= Time.deltaTime;
        bool currentGone = currentFoodTarget == null;

        if (currentGone || foodRetargetTimer <= 0f)
        {
            foodRetargetTimer = foodRetargetInterval;

            Transform newTarget = FindBestFoodTarget();

            if (newTarget != currentFoodTarget)
            {
                ReleaseFoodClaim();
                currentFoodTarget = newTarget;
                if (currentFoodTarget != null) foodClaims[currentFoodTarget] = this;
            }
        }
    }

    Transform FindBestFoodTarget()
    {
        Transform bestFree = null;
        float bestFreeDist = float.MaxValue;

        Transform bestAny = null;
        float bestAnyDist = float.MaxValue;

        foreach (var c in scanResults)
        {
            if (!c.CompareTag("XP")) continue;

            float d = Vector2.Distance(transform.position, c.transform.position);

            bool claimedByOther = foodClaims.TryGetValue(c.transform, out BotAI claimer) && claimer != this;

            if (!claimedByOther && d < bestFreeDist)
            {
                bestFreeDist = d;
                bestFree = c.transform;
            }

            if (d < bestAnyDist)
            {
                bestAnyDist = d;
                bestAny = c.transform;
            }
        }

        return bestFree != null ? bestFree : bestAny;
    }

    void ReleaseFoodClaim()
    {
        if (currentFoodTarget != null &&
            foodClaims.TryGetValue(currentFoodTarget, out BotAI claimer) &&
            claimer == this)
        {
            foodClaims.Remove(currentFoodTarget);
        }
    }

    void HandleBoost(Transform threat, Transform prey)
    {
        if (boostSystem == null || !boostSystem.IsFull) return;

        bool inDanger = threat != null && Vector2.Distance(transform.position, threat.position) < dangerBoostRadius;
        bool closingForKill = prey != null && Vector2.Distance(transform.position, prey.position) < huntBoostRadius;

        if (inDanger || closingForKill)
        {
            boostSystem.TryActivateBoost();
        }
    }

    Vector2 ClampAgainstBoundary(Vector2 dir)
    {
        Vector2 pos = transform.position;
        float dist = pos.magnitude;
        float threshold = arenaRadius * boundaryAvoidStart;

        if (dist < threshold) return dir;

        Vector2 outwardNormal = pos.normalized;
        float outwardAmount = Vector2.Dot(dir, outwardNormal);

        if (outwardAmount > 0f)
        {
            dir -= outwardNormal * outwardAmount;
        }

        if (dir.sqrMagnitude < 0.01f)
        {
            dir = -outwardNormal;
        }

        return dir.normalized;
    }

    Vector2 UpdateWander()
    {
        wanderTimer += Time.deltaTime;

        if (wanderTimer >= wanderChangeInterval)
        {
            wanderTimer = 0f;
            float turn = Random.Range(-wanderMaxTurnAngle, wanderMaxTurnAngle);
            wanderDirection = Quaternion.Euler(0, 0, turn) * wanderDirection;
        }

        return wanderDirection;
    }

    Vector2 CalculateSeparation()
    {
        Vector2 pushAway = Vector2.zero;
        int count = 0;

        foreach (var c in scanResults)
        {
            if (c.isTrigger) continue;
            if (c.transform == transform || !c.CompareTag("Player")) continue;

            float dist = Vector2.Distance(transform.position, c.transform.position);
            if (dist < separationRadius && dist > 0.01f)
            {
                Vector2 away = (Vector2)(transform.position - c.transform.position) / dist;
                pushAway += away;
                count++;
            }
        }

        if (count > 0) pushAway /= count;
        return pushAway;
    }

    Transform FindClosestPlayer(bool wantBigger, float maxRange)
    {
        Transform best = null;
        float bestDist = float.MaxValue;

        foreach (var c in scanResults)
        {
            if (c.isTrigger) continue;
            if (c.transform == transform || !c.CompareTag("Player")) continue;

            PlayerProgression other = c.GetComponent<PlayerProgression>();
            if (other == null) continue;

            bool isBigger = other.currentSides > progression.currentSides;
            if (isBigger != wantBigger) continue;

            float d = Vector2.Distance(transform.position, c.transform.position);
            if (d > maxRange) continue;
            if (d < bestDist) { bestDist = d; best = c.transform; }
        }
        return best;
    }
}