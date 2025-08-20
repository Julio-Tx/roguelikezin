using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 10f;
    public float damage = 1f;
    public float lifetime = 2f; // Bullet will destroy itself after this time
    
    [Header("Visual Effects")]
    [SerializeField] private GameObject fireballPrefab; // Will be assigned via script
    private GameObject fireballInstance;

    private void Start()
    {
        // Note: Fireball visual effect is now handled by PlayerShooterClean.cs
        // CreateFireballEffect(); // Disabled to avoid duplicate fireballs
        
        Destroy(gameObject, lifetime);
    }

    private void CreateFireballEffect()
    {
        // Try to load one of the sidefire prefabs from PixelFX
        GameObject fireballPrefab = Resources.Load<GameObject>("PixelFX_vol1/Pref/sidefire3");
        
        if (fireballPrefab == null)
        {
            // Fallback: try to load from different path
            fireballPrefab = Resources.Load<GameObject>("Pref/sidefire3");
        }
        
        if (fireballPrefab != null)
        {
            // Create the fireball effect as a child of the bullet
            fireballInstance = Instantiate(fireballPrefab, transform);
            fireballInstance.transform.localPosition = Vector3.zero;
            fireballInstance.transform.localScale = Vector3.one * 0.5f; // Make it smaller if needed
            
            Debug.Log("Bullet: Fireball effect created successfully!");
        }
        else
        {
            Debug.LogWarning("Bullet: Could not load fireball prefab. Make sure PixelFX_vol1 prefabs are in Resources folder or accessible.");
            // Create a simple colored sprite as fallback
            CreateSimpleFireballSprite();
        }
    }
    
    private void CreateSimpleFireballSprite()
    {
        // Fallback: create a simple orange circle sprite
        GameObject simpleFireball = new GameObject("Simple Fireball");
        simpleFireball.transform.SetParent(transform, false);
        
        SpriteRenderer sr = simpleFireball.AddComponent<SpriteRenderer>();
        
        // Create a simple circle texture
        Texture2D texture = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];
        Vector2 center = new Vector2(16, 16);
        
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance <= 12f)
                {
                    float alpha = 1f - (distance / 12f);
                    colors[y * 32 + x] = new Color(1f, 0.5f, 0f, alpha); // Orange with fade
                }
                else
                {
                    colors[y * 32 + x] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(colors);
        texture.Apply();
        
        Sprite fireballSprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        sr.sprite = fireballSprite;
        sr.sortingOrder = 1;
        
        Debug.Log("Bullet: Created simple fireball sprite as fallback");
    }

    private void Update()
    {
        // Move forward in the direction the bullet is facing (based on rotation)
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}