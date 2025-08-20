using UnityEngine;
using System.Collections.Generic;

public class InfiniteMapGenerator : MonoBehaviour
{
    [Header("Chunk Settings")]
    [SerializeField] private float chunkSize = 12f;
    [SerializeField] private int viewDistance = 4;
    [SerializeField] private Color groundColor = new Color(0.1f, 0.12f, 0.15f); // Dark blue-grey

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    private Dictionary<Vector2Int, MapChunk> activeChunks = new Dictionary<Vector2Int, MapChunk>();
    private Queue<MapChunk> chunkPool = new Queue<MapChunk>();
    private Vector2Int currentPlayerChunk;

    private void Start()
    {
        if (playerTransform == null)
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        }

        UpdateChunks();
    }

    private void Update()
    {
        Vector2Int newPlayerChunk = GetChunkPosition(playerTransform.position);
        
        if (newPlayerChunk != currentPlayerChunk)
        {
            currentPlayerChunk = newPlayerChunk;
            UpdateChunks();
        }
    }

    private void UpdateChunks()
    {
        // Mark all chunks for removal
        HashSet<Vector2Int> chunksToKeep = new HashSet<Vector2Int>();
        
        // Calculate which chunks should be active
        for (int x = -viewDistance; x <= viewDistance; x++)
        {
            for (int y = -viewDistance; y <= viewDistance; y++)
            {
                Vector2Int chunkPos = currentPlayerChunk + new Vector2Int(x, y);
                chunksToKeep.Add(chunkPos);

                if (!activeChunks.ContainsKey(chunkPos))
                {
                    CreateChunk(chunkPos);
                }
            }
        }

        // Remove chunks that are too far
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
            RecycleChunk(activeChunks[chunkPos]);
            activeChunks.Remove(chunkPos);
        }
    }

    private Vector2Int GetChunkPosition(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / chunkSize),
            Mathf.FloorToInt(worldPosition.y / chunkSize)
        );
    }

    private void CreateChunk(Vector2Int position)
    {
        MapChunk chunk;
        
        // Try to reuse a chunk from the pool
        if (chunkPool.Count > 0)
        {
            chunk = chunkPool.Dequeue();
        }
        else
        {
            // Create new chunk if pool is empty
            GameObject chunkObj = new GameObject($"Chunk_{position.x}_{position.y}");
            chunkObj.transform.parent = transform;
            chunk = chunkObj.AddComponent<MapChunk>();
        }

        chunk.gameObject.SetActive(true);
        chunk.Initialize(position, chunkSize, groundColor);
        activeChunks.Add(position, chunk);
    }

    private void RecycleChunk(MapChunk chunk)
    {
        chunk.gameObject.SetActive(false);
        chunkPool.Enqueue(chunk);
    }
}