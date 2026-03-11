using UnityEngine;

public class ShadowEntity : MonoBehaviour
{
    private PlayerStats targetPlayer;
    private DurabilityManager targetDurability;
    
    [Header("Shadow Drain Settings")]
    public float hpDrainPerSecond = 5f;
    public float sanityDrainPerSecond = 10f;

    public void Initialize(GameObject player)
    {
        targetPlayer = player.GetComponent<PlayerStats>();
        targetDurability = player.GetComponent<DurabilityManager>();
        
        Debug.LogError("A Shadow has spawned behind you!");
    }

    private void Update()
    {
        if (targetPlayer == null || targetDurability == null) return;

        // Check if player has a light source equipped
        bool hasLight = false;
        if (targetDurability.equippedItem != null && targetDurability.equippedItem.itemName.Contains("Torch"))
        {
            hasLight = true;
            
            // Burning the torch
            targetDurability.HandleAttackDegradation(); // Abusing this method to degrade the torch
        }

        if (hasLight)
        {
            Debug.Log("The Shadow recoils from the light and vanishes!");
            Destroy(gameObject);
            return;
        }

        // Damage the player and rot their mind
        targetPlayer.health -= Mathf.RoundToInt(hpDrainPerSecond * Time.deltaTime);
        targetPlayer.DrainSanity(sanityDrainPerSecond * Time.deltaTime);
        
        if (targetPlayer.health <= 0)
        {
            Debug.LogError("The Shadows have consumed you in the darkness...");
            targetPlayer.health = 0;
            // Handle death
        }
    }
}
