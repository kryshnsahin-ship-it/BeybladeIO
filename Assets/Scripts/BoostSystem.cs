using UnityEngine;
using System.Collections;

public class BoostSystem : MonoBehaviour
{
    public float maxEnergy = 100f;
    public float boostDuration = 3f;
    public float boostSpeedMultiplier = 2.2f;
    public float trailInterval = 0.1f;
    public float ownerImmunityDuration = 1.5f;
    public GameObject xpParticlePrefab;

    public float CurrentEnergy { get; private set; }
    public bool IsBoosting { get; private set; }
    public bool IsFull => CurrentEnergy >= maxEnergy;

    private PlayerController controller;
    private PlayerProgression progression;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        progression = GetComponent<PlayerProgression>();
    }

    public void AddEnergy(float amount)
    {
        if (IsBoosting) return;
        CurrentEnergy = Mathf.Min(maxEnergy, CurrentEnergy + amount);
    }

    public void TryActivateBoost()
    {
        if (!IsFull || IsBoosting) return;
        if (progression.currentSides <= 3) return; // harcayacak köþen yoksa boost yapýlamaz

        CurrentEnergy = 0f;
        progression.RemoveOneSide(); // bedel: bir köþen gidiyor, gövden küçülüyor
        StartCoroutine(BoostRoutine());
    }

    IEnumerator BoostRoutine()
    {
        IsBoosting = true;
        controller.SetBoostMultiplier(boostSpeedMultiplier);

        float elapsed = 0f;
        float trailTimer = 0f;

        while (elapsed < boostDuration)
        {
            elapsed += Time.deltaTime;
            trailTimer += Time.deltaTime;

            if (trailTimer >= trailInterval)
            {
                trailTimer = 0f;
                DropTrailParticle();
            }

            yield return null;
        }

        controller.SetBoostMultiplier(1f);
        IsBoosting = false;
    }

    void DropTrailParticle()
    {
        if (xpParticlePrefab == null) return;

        Vector2 behindDir = -transform.up;
        Vector2 spawnPos = (Vector2)transform.position + behindDir * 0.5f;

        GameObject particle = Instantiate(xpParticlePrefab, spawnPos, Quaternion.identity);
        XPParticle xp = particle.GetComponent<XPParticle>();
        if (xp != null)
        {
            xp.SetOwnerImmunity(gameObject, ownerImmunityDuration);
            xp.Launch(behindDir, 1.5f);
        }
    }
}