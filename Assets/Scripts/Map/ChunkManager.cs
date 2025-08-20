using UnityEngine;
using System.Collections.Generic;

public class ChunkManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float chunkSize = 10f;
    [SerializeField] private int viewDistance = 3; // How many chunks to load in each direction
    [SerializeField] private Transform playerTransform; // Reference to the player

    private Dictionary<Vector2Int, MapChunk> activeChunks = new Dictionary<Vector2Int, MapChunk>();
    private Vector2Int lastPlayerChunk;

    void Start()
    {
        if (playerTransform == null)
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
            if (playerTransform == null)
            {
                Debug.LogError("No player found! Make sure your player has the 'Player' tag.");
                return;
            }
        }

        UpdateChunks();
    }

    void Update()
    {
        Vector2Int currentPlayerChunk = GetChunkPosition(playerTransform.position);

        // Only update chunks if player has moved to a different chunk
        if (currentPlayerChunk != lastPlayerChunk)
        {
            UpdateChunks();
            lastPlayerChunk = currentPlayerChunk;
        }
    }

    private Vector2Int GetChunkPosition(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / chunkSize),
            Mathf.FloorToInt(worldPosition.y / chunkSize)
        );
    }

    private void UpdateChunks()
    {
        Vector2Int playerChunkPos = GetChunkPosition(playerTransform.position);
        HashSet<Vector2Int> chunksToKeep = new HashSet<Vector2Int>();

        // Determine which chunks should be active
        for (int x = -viewDistance; x <= viewDistance; x++)
        {
            for (int y = -viewDistance; y <= viewDistance; y++)
            {
                Vector2Int chunkPos = playerChunkPos + new Vector2Int(x, y);
                chunksToKeep.Add(chunkPos);

                // Create chunk if it doesn't exist
                if (!activeChunks.ContainsKey(chunkPos))
                {
                    CreateChunk(chunkPos);
                }
            }
        }

        // Remove chunks that are too far from player
        List<Vector2Int> chunksToRemove = new List<Vector2Int>();
        foreach (var chunk in activeChunks)
        {
            if (!chunksToKeep.Contains(chunk.Key))
            {
                chunksToRemove.Add(chunk.Key);
            }
        }

        foreach (var chunkPos in chunksToRemove)
        {
            DestroyChunk(chunkPos);
        }
    }

    private void CreateChunk(Vector2Int position)
    {
        GameObject chunkObj = new GameObject($"Chunk {position.x}, {position.y}");
        chunkObj.transform.parent = transform;

        MapChunk chunk = chunkObj.AddComponent<MapChunk>();
        chunk.Initialize(position, chunkSize, Color.white);
        
        activeChunks.Add(position, chunk);
    }

    private void DestroyChunk(Vector2Int position)
    {
        if (activeChunks.TryGetValue(position, out MapChunk chunk))
        {
            if (chunk != null)
            {
                Destroy(chunk.gameObject);
            }
            activeChunks.Remove(position);
        }
    }

    // Optional: Call this when cleaning up or changing scenes
    private void ClearAllChunks()
    {
        foreach (var chunk in activeChunks.Values)
        {
            if (chunk != null)
            {
                Destroy(chunk.gameObject);
            }
        }
        activeChunks.Clear();
    }

    void OnDestroy()
    {
        ClearAllChunks();
    }
}