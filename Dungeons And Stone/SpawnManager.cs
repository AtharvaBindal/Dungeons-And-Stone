using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(RoomGenerator))]
public class SpawnManager : MonoBehaviour
{
    private RoomGenerator roomGenerator;

    [Header("Floor Settings")]
    public int currentFloorLevel = 1;

    [Header("Prefabs & Loot")]
    public GameObject enemyPrefab; // Assuming a single generic prefab for now
    public GameObject soulStonePrefab; 

    private void Start()
    {
        roomGenerator = GetComponent<RoomGenerator>();
        
        // Wait a frame or hook into a "GenerationComplete" event to ensure rooms exist
        Invoke(nameof(PopulateLabyrinth), 0.5f);
    }

    private void PopulateLabyrinth()
    {
        if (roomGenerator.generatedRooms.Count == 0) return;

        int activeEnemies = 0;
        int activeStones = 0;

        foreach (RoomGenerator.RoomData roomData in roomGenerator.generatedRooms)
        {
            RectInt room = roomData.bounds;
            
            // Determine density based on Floor level (Deeper = More stuff)
            int numEnemies = Random.Range(0, 1 + currentFloorLevel);
            int numStones = Random.Range(0, 3);

            if (roomData.isCorrupted)
            {
                numEnemies += 2; // Extra shadows in the abyss
                numStones += 1; // Guaranteed extra loot
            }

            // Spawn Enemies
            if (enemyPrefab != null)
            {
                for (int i = 0; i < numEnemies; i++)
                {
                    Vector3 spawnPos = GetRandomPositionInRoom(room);
                    Instantiate(enemyPrefab, spawnPos, Quaternion.identity, this.transform);
                    activeEnemies++;
                }
            }

            // Spawn Soul Stones
            if (soulStonePrefab != null)
            {
                for (int i = 0; i < numStones; i++)
                {
                    Vector3 spawnPos = GetRandomPositionInRoom(room);
                    Instantiate(soulStonePrefab, spawnPos, Quaternion.identity, this.transform);
                    activeStones++;
                }
            }
        }
        
        Debug.LogWarning($"--- FLOOR {currentFloorLevel} POPULATED ---");
        Debug.Log($"Entities Spawned: {activeEnemies} Enemies | {activeStones} Soul Stones.");
    }

    private Vector3 GetRandomPositionInRoom(RectInt room)
    {
        float x = Random.Range(room.xMin + 1, room.xMax - 1);
        float z = Random.Range(room.yMin + 1, room.yMax - 1);
        return new Vector3(x, 1f, z); // Assuming Y=1 is floor height
    }
}
