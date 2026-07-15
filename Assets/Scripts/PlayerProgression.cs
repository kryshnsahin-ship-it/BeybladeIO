using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Header("Baþlangýç ve Sýnýrlar")]
    public int currentSides = 3;
    public int maxSides = 30;

    [Header("XP Ayarlarý")]
    public float currentXP = 0f;
    public float baseXPRequirement = 25f;
    public float xpExponentialFactor = 1.65f;

    [Header("Büyüme Ayarlarý")]
    public float baseRadius = 1f;
    public float radiusPerSide = 0.15f;
    public float baseMoveSpeed = 6f;
    public float minMoveSpeed = 2f;

    [Header("Manevra Kabiliyeti (büyüdükçe dönüþ kavisi geniþler)")]
    public float baseTurnSpeed = 220f;
    public float minTurnSpeed = 55f;

    [Header("Kütle (büyüdükçe aðýrlaþýr, itilmesi zorlaþýr)")]
    public float baseMass = 1f;
    public float massPerSide = 0.4f;

    [Header("Erime Algýlama Payý (gövdeden ne kadar taþsýn)")]
    public float meltDetectorPadding = 0.3f;

    private PolygonMeshGenerator meshGen;
    private CircleCollider2D physicalCollider;
    private CircleCollider2D meltDetectorCollider;
    private PlayerController controller;
    private Rigidbody2D rb;

    void Awake()
    {
        meshGen = GetComponentInChildren<PolygonMeshGenerator>();
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();

        CircleCollider2D[] colliders = GetComponents<CircleCollider2D>();
        foreach (var c in colliders)
        {
            if (c.isTrigger) meltDetectorCollider = c;
            else physicalCollider = c;
        }
    }

    void Start()
    {
        ApplyStats();
    }

    public float XPRequiredForNextLevel()
    {
        return baseXPRequirement * Mathf.Pow(xpExponentialFactor, currentSides - 3);
    }

    public void AddXP(float amount)
    {
        if (currentSides >= maxSides) return;

        currentXP += amount;

        while (currentXP >= XPRequiredForNextLevel() && currentSides < maxSides)
        {
            currentXP -= XPRequiredForNextLevel();
            currentSides++;
            ApplyStats();
        }
    }

    public void RemoveOneSide()
    {
        currentSides = Mathf.Max(3, currentSides - 1);
        currentXP = 0f;
        ApplyStats();
    }

    public void ResetProgress()
    {
        currentSides = 3;
        currentXP = 0f;
        ApplyStats();
    }

    void ApplyStats()
    {
        float radius = baseRadius + (currentSides - 3) * radiusPerSide;
        meshGen.GenerateMesh(currentSides, radius);

        if (physicalCollider != null) physicalCollider.radius = radius;
        if (meltDetectorCollider != null) meltDetectorCollider.radius = radius + meltDetectorPadding;

        float t = Mathf.InverseLerp(3, maxSides, currentSides);
        controller.moveSpeed = Mathf.Lerp(baseMoveSpeed, minMoveSpeed, t);
        controller.turnSpeed = Mathf.Lerp(baseTurnSpeed, minTurnSpeed, t);

        rb.mass = baseMass + (currentSides - 3) * massPerSide;
    }
}