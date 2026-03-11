using UnityEngine;
using System.Collections.Generic;

public class RoomGenerator : MonoBehaviour
{
    [Header("Labyrinth Dimensions")]
    public int dungeonWidth = 50;
    public int dungeonHeight = 50;
    public int minRoomSize = 10;
    
    [Header("Generation (Visuals)")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    
    [Header("Abyss Settings")]
    public GameObject corruptedFloorPrefab; // Visually distinct
    public float corruptedRoomChance = 0.15f; // 15% chance a room is corrupted
    
    // Changing this from RectInt to a custom struct to hold corruption state
    public struct RoomData
    {
        public RectInt bounds;
        public bool isCorrupted;
    }
    
    public List<RoomData> generatedRooms = new List<RoomData>();

    private void Start()
    {
        GenerateLabyrinth();
    }

    public void GenerateLabyrinth()
    {
        generatedRooms.Clear();
        // Clear previous children just in case
        foreach (Transform child in transform) { Destroy(child.gameObject); }

        RectInt rootNode = new RectInt(0, 0, dungeonWidth, dungeonHeight);
        BSP(rootNode);

        DrawVisuals();
    }

    /// <summary>
    /// Binary Space Partitioning Algorithm
    /// </summary>
    private void BSP(RectInt node)
    {
        // If the node is small enough, make it a room and stop partitioning
        if (node.width < minRoomSize * 2 || node.height < minRoomSize * 2)
        {
            CreateRoom(node);
            return;
        }

        // Randomly decide to split horizontally or vertically
        bool splitHorizontal = Random.value > 0.5f;
        if (node.width > node.height && node.width / node.height >= 1.25) splitHorizontal = false;
        else if (node.height > node.width && node.height / node.width >= 1.25) splitHorizontal = true;

        int max = (splitHorizontal ? node.height : node.width) - minRoomSize;
        if (max <= minRoomSize)
        {
            CreateRoom(node);
            return;
        }

        int splitPoint = Random.Range(minRoomSize, max);

        // Child Nodes
        RectInt node1, node2;

        if (splitHorizontal)
        {
            node1 = new RectInt(node.x, node.y, node.width, splitPoint);
            node2 = new RectInt(node.x, node.y + splitPoint, node.width, node.height - splitPoint);
        }
        else
        {
            node1 = new RectInt(node.x, node.y, splitPoint, node.height);
            node2 = new RectInt(node.x + splitPoint, node.y, node.width - splitPoint, node.height);
        }

        BSP(node1);
        BSP(node2);
    }

    private void CreateRoom(RectInt containerNode)
    {
        // Add random padding to make rooms not perfectly touch the edges of the partitions
        int roomWidth = Random.Range(minRoomSize - 2, containerNode.width - 2);
        int roomHeight = Random.Range(minRoomSize - 2, containerNode.height - 2);

        int roomX = containerNode.x + Random.Range(1, containerNode.width - roomWidth - 1);
        int roomY = containerNode.y + Random.Range(1, containerNode.height - roomHeight - 1);

        RectInt roomBounds = new RectInt(roomX, roomY, roomWidth, roomHeight);
        
        bool corrupted = Random.value <= corruptedRoomChance;
        
        generatedRooms.Add(new RoomData { bounds = roomBounds, isCorrupted = corrupted });
    }

    private void DrawVisuals()
    {
        if (floorPrefab == null || wallPrefab == null)
        {
            Debug.LogWarning("RoomGenerator: Cannot draw visuals, missing prefabs. Did logic only.");
            return;
        }

        foreach (var room in generatedRooms)
        {
            // Pick prefab based on corruption state
            GameObject selectedPrefab = room.isCorrupted && corruptedFloorPrefab != null 
                ? corruptedFloorPrefab 
                : floorPrefab;

            // Spawn a simple plane/cube scaled to the room size
            GameObject floor = Instantiate(selectedPrefab, new Vector3(room.bounds.x + (room.bounds.width/2f), 0, room.bounds.y + (room.bounds.height/2f)), Quaternion.identity, this.transform);
            floor.transform.localScale = new Vector3(room.bounds.width, 1, room.bounds.height);
            
            // If corrupted, add the sanity draining effect over the entire room area
            if (room.isCorrupted)
            {
                CorruptedRoomEffect effect = floor.AddComponent<CorruptedRoomEffect>();
                BoxCollider col = floor.GetComponent<BoxCollider>();
                if (col == null) col = floor.AddComponent<BoxCollider>();
                // Adjust collider slightly up to catch player
                col.center = new Vector3(0, 1, 0); 
                col.size = new Vector3(1, 2, 1); // 1x1x1 is relative to the scale we just set on the transform
            }
            
            // To be complete, you'd spawn walls around the perimeters and calculate Corridors connecting 
            // the nodes, but for the scope, this establishes the basic BSP functionality.
        }
        Debug.Log($"Labyrinth Generated: {generatedRooms.Count} Rooms Carved.");
    }
}
