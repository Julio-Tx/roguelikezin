using UnityEngine;

public class FireballBulletSetup : MonoBehaviour
{
    [Header("Fireball Setup")]
    [SerializeField] private GameObject sideFirePrefab; // Drag sidefire3 prefab here in inspector
    
    [Header("Debug")]
    [SerializeField] private bool createTestBullet = false;
    
    void Start()
    {
        if (createTestBullet)
        {
            CreateTestFireballBullet();
        }
    }
    
    void Update()
    {
        // Press 'F' to create a test fireball bullet
        if (Input.GetKeyDown(KeyCode.F))
        {
            CreateTestFireballBullet();
        }
    }
    
    void CreateTestFireballBullet()
    {
        // Create a bullet GameObject
        GameObject bullet = new GameObject("Fireball Bullet");
        bullet.transform.position = transform.position + Vector3.right * 2f;
        
        // Add Bullet script
        Bullet bulletScript = bullet.AddComponent<Bullet>();
        
        // Add Rigidbody2D for physics
        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0; // No gravity for bullets
        
        // Add Collider for collision detection
        CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.2f;
        
        // If we have a fireball prefab assigned, create it manually
        if (sideFirePrefab != null)
        {
            GameObject fireball = Instantiate(sideFirePrefab, bullet.transform);
            fireball.transform.localPosition = Vector3.zero;
            fireball.transform.localScale = Vector3.one * 0.5f; // Adjust size
            
            Debug.Log("FireballBulletSetup: Created test bullet with assigned fireball prefab");
        }
        else
        {
            Debug.Log("FireballBulletSetup: Created test bullet - fireball will be created by Bullet script");
        }
    }
    
    // Alternative method: Create fireball bullet with direct prefab reference
    public GameObject CreateFireballBulletWithPrefab(Vector3 position, Vector3 direction)
    {
        GameObject bullet = new GameObject("Fireball Bullet");
        bullet.transform.position = position;
        
        // Add components
        Bullet bulletScript = bullet.AddComponent<Bullet>();
        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        
        CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.2f;
        
        // Set direction
        bullet.transform.right = direction;
        
        // Add fireball effect if prefab is assigned
        if (sideFirePrefab != null)
        {
            GameObject fireball = Instantiate(sideFirePrefab, bullet.transform);
            fireball.transform.localPosition = Vector3.zero;
            fireball.transform.localScale = Vector3.one * 0.5f;
        }
        
        return bullet;
    }
}