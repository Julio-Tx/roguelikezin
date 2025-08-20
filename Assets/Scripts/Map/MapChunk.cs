using UnityEngine;

public class MapChunk : MonoBehaviour
{
    public Vector2Int ChunkPosition { get; private set; }
    public float ChunkSize { get; private set; }

    private SpriteRenderer spriteRenderer;

    // References to grass textures
    private static Sprite grassUp;
    private static Sprite grassDown;
    private static Sprite grassLeft;
    private static Sprite grassRight;

    // Load textures only once
    private static void LoadGrassTextures()
    {
        if (grassUp == null)
        {
            // Load all grass textures
            string basePath = "Handpainted_Grass_and_Ground_Textures/Textures/Grass/Grass_normal/";
            Texture2D texUp = Resources.Load<Texture2D>(basePath + "Grass_normal_up");
            Texture2D texDown = Resources.Load<Texture2D>(basePath + "Grass_normal_down");
            Texture2D texLeft = Resources.Load<Texture2D>(basePath + "Grass_normal_left");
            Texture2D texRight = Resources.Load<Texture2D>(basePath + "Grass_normal_right");

            if (texUp != null)
            {
                grassUp = Sprite.Create(texUp, new Rect(0, 0, texUp.width, texUp.height), new Vector2(0.5f, 0.5f));
                grassDown = Sprite.Create(texDown, new Rect(0, 0, texDown.width, texDown.height), new Vector2(0.5f, 0.5f));
                grassLeft = Sprite.Create(texLeft, new Rect(0, 0, texLeft.width, texLeft.height), new Vector2(0.5f, 0.5f));
                grassRight = Sprite.Create(texRight, new Rect(0, 0, texRight.width, texRight.height), new Vector2(0.5f, 0.5f));
            }
            else
            {
                Debug.LogError("Failed to load grass textures. Make sure they are in a Resources folder!");
            }
        }
    }
    
    public void Initialize(Vector2Int position, float size, Color tintColor)
    {
        ChunkPosition = position;
        ChunkSize = size;
        
        // Set position
        transform.position = new Vector3(position.x * size, position.y * size, 0);
        
        // Ensure we have a SpriteRenderer
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        // Load textures if needed
        LoadGrassTextures();
        
        // Create child objects for the grass pattern
        CreateGrassPattern();
    }

    private void CreateGrassPattern()
    {
        // Clear any existing children
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        float tileSize = ChunkSize * 2.0f; // Match the new textureScale
        
        // Create a 2x2 pattern of grass tiles, positioned edge to edge
        CreateGrassTile(new Vector2(-tileSize/2, tileSize/2), grassUp);
        CreateGrassTile(new Vector2(tileSize/2, tileSize/2), grassRight);
        CreateGrassTile(new Vector2(-tileSize/2, -tileSize/2), grassLeft);
        CreateGrassTile(new Vector2(tileSize/2, -tileSize/2), grassDown);
    }

    private void CreateGrassTile(Vector2 position, Sprite sprite)
    {
        if (sprite == null) return;

        GameObject tile = new GameObject("GrassTile");
        tile.transform.parent = transform;
        // Add z-position to ensure tiles render in the correct order
        tile.transform.localPosition = new Vector3(position.x, position.y, position.y);
        
        SpriteRenderer tileRenderer = tile.AddComponent<SpriteRenderer>();
        tileRenderer.sprite = sprite;
        tileRenderer.sortingOrder = -1;
        
        // Reduced the textureScale from 10.0f to 2.0f
        float textureScale = 2.0f; // Adjust this value if needed
        float scaleX = (ChunkSize / 2f / sprite.bounds.size.x) * textureScale;
        float scaleY = (ChunkSize / 2f / sprite.bounds.size.y) * textureScale;
        tile.transform.localScale = new Vector3(scaleX, scaleY, 1);
        
        tileRenderer.sortingOrder = -1;
    }
}