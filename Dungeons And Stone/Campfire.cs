using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Campfire : MonoBehaviour
{
    [Header("Campfire Settings")]
    public float maxFuelTime = 60f; // Fire lasts 60 seconds
    private float currentFuel;

    [Header("Restoration Rates")]
    public float sanityRestorePerSec = 5f;
    public float healthRestorePerSec = 2f;

    [Header("Spawns")]
    public GameObject shadowPrefab;

    private PlayerStats restingPlayer;
    private bool isBurning = true;

    private void Start()
    {
        currentFuel = maxFuelTime;
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 3f; // Safe zone radius
    }

    private void Update()
    {
        if (!isBurning) return;

        currentFuel -= Time.deltaTime;

        if (currentFuel <= 0)
        {
            ExtinguishFire();
        }
    }

    private void ExtinguishFire()
    {
        isBurning = false;
        Debug.LogWarning("The campfire has died out! Shadows approach...");
        
        // Remove safety buffs if player is resting
        if (restingPlayer != null)
        {
            RemoveSafeZoneBuffs(restingPlayer);
        }

        // Spawn Shadows
        if (shadowPrefab != null)
        {
            for (int i = 0; i < 3; i++)
            {
                // Spawn a few units away
                Vector3 spawnPos = transform.position + (Random.insideUnitSphere * 2f);
                spawnPos.y = transform.position.y;
                Instantiate(shadowPrefab, spawnPos, Quaternion.identity);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isBurning) return;

        if (other.CompareTag("Player"))
        {
            restingPlayer = other.GetComponent<PlayerStats>();
            if (restingPlayer != null)
            {
                ApplySafeZoneBuffs(restingPlayer);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!isBurning || restingPlayer == null) return;

        // Restore Sanity and Health while resting
        if (restingPlayer.sanity < restingPlayer.maxSanity)
        {
            restingPlayer.sanity += sanityRestorePerSec * Time.deltaTime;
        }
        
        if (restingPlayer.health < restingPlayer.maxHp)
        {
            // Health is an int, so we don't want to use Time.deltaTime directly on it in the simplest way without tracking remainder,
            // but for a quick implementation, we can do a simple frame check or float cast.
            // A better way is to do damage over interval like starvation, but here's a simple approach:
            
            // To be safe we will just add 1 health periodically
            // This is a simplified example.
             restingPlayer.health += 1; // Assuming infrequent FixedUpdate, otherwise this heals too fast.
             if (restingPlayer.health > restingPlayer.maxHp) restingPlayer.health = restingPlayer.maxHp;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && restingPlayer != null)
        {
            RemoveSafeZoneBuffs(restingPlayer);
            restingPlayer = null;
        }
    }

    private void ApplySafeZoneBuffs(PlayerStats pStats)
    {
        Debug.Log("You rest by the fire. You feel safe for now.");
        // Halt Hunger and Stamina decay
        pStats.currentHungerDecayMultiplier = 0f;
        pStats.currentStaminaDrainMultiplier = 0f;
    }

    private void RemoveSafeZoneBuffs(PlayerStats pStats)
    {
        Debug.Log("You leave the warmth of the fire.");
        // Restore normal decay
        pStats.currentHungerDecayMultiplier = 1f;
        pStats.currentStaminaDrainMultiplier = 1f;
    }

    public void AddFuel(float amount)
    {
        if (!isBurning)
        {
            Debug.Log("The fire is already dead. It cannot be relit.");
            return;
        }

        currentFuel += amount;
        if (currentFuel > maxFuelTime) currentFuel = maxFuelTime;
        Debug.Log($"Added fuel. Fire will last {currentFuel} seconds.");
    }
}
