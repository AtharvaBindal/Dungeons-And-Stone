using UnityEngine;

public class FloorBoss : MonoBehaviour
{
    [Header("Boss Details")]
    public string bossName = "Nameless Abomination";
    public int floorLevel = 1;
    
    [Header("Rewards")]
    public int expReward = 500;
    public int fameReward = 10;

    [Header("Dependencies")]
    public PlayerStats playerStats;
    // In a full game, this would hook into a central Event Manager or GameManager
    // But for this vertical slice, we'll directly reference the Player

    /// <summary>
    /// Call this function when the Boss's health reaches 0.
    /// </summary>
    public void DefeatBoss()
    {
        Debug.LogWarning($"--- FLOOR {floorLevel} BOSS DEFEATED: {bossName} ---");
        
        if (playerStats != null)
        {
            // 1. Grant massive EXP
            playerStats.GainExp(expReward);

            // 2. Grant Fame (Scouting/Town Rank points)
            playerStats.GainFame(fameReward);

            Debug.Log($"Your victory echoes through the Labyrinth! You return to town with +{fameReward} Fame.");
        }
        else
        {
            Debug.LogWarning("FloorBoss couldn't find PlayerStats to grant rewards.");
        }

        // 3. Destroy or Disable the Boss
        gameObject.SetActive(false);
    }

    // For testing purposes in a barren scene
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B)) // Press 'B' for Boss Kill
        {
            DefeatBoss();
        }
    }
}
