using UnityEngine;

public class XPOrb : MonoBehaviour
{
    [Header("XP Settings")]
    [SerializeField] private int xpValue = 1;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float attractionRange = 3f;
    
    private Transform player;
    private bool isBeingAttracted = false;
    private PlayerLevel playerLevel;

    private void Start()
    {
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerLevel = playerObj.GetComponent<PlayerLevel>();
        }

        // Setup visual appearance
        SetupVisuals();
    }

    private void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Start attraction when player gets close
        if (distanceToPlayer <= attractionRange)
        {
            isBeingAttracted = true;
        }

        // Move towards player if being attracted
        if (isBeingAttracted)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

            // Collect XP when touching player
            if (distanceToPlayer <= 0.5f)
            {
                CollectXP();
            }
        }
    }

    private void CollectXP()
    {
        if (playerLevel != null)
        {
            playerLevel.AddXP(xpValue);
        }

        // Destroy the orb
        Destroy(gameObject);
    }

    private void SetupVisuals()
    {
        // Create a simple visual for the XP orb
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
        }

        // Create a simple circle sprite for XP orb
        Texture2D orbTexture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                Vector2 center = new Vector2(16, 16);
                float distance = Vector2.Distance(new Vector2(x, y), center);
                
                if (distance <= 12)
                {
                    // Create gradient effect
                    float alpha = 1f - (distance / 12f);
                    pixels[y * 32 + x] = new Color(0.3f, 0.8f, 1f, alpha); // Blue XP orb
                }
                else
                {
                    pixels[y * 32 + x] = Color.clear;
                }
            }
        }
        
        orbTexture.SetPixels(pixels);
        orbTexture.Apply();
        
        Sprite orbSprite = Sprite.Create(orbTexture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 100f);
        sr.sprite = orbSprite;
        sr.sortingOrder = 1; // Above ground
    }

    public void SetXPValue(int value)
    {
        xpValue = value;
        
        // Scale orb size based on XP value
        float scale = Mathf.Clamp(0.5f + (value * 0.1f), 0.5f, 2f);
        transform.localScale = Vector3.one * scale;
    }

    private void OnDrawGizmos()
    {
        // Show attraction range in editor
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attractionRange);
    }
}