using UnityEngine;

public class PlayerShooterClean : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private float shootInterval = 1f;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private int fireballType = 4; // 1-5, which yfire prefab to use (changed from sidefire)
    
    private float nextShootTime;
    private Transform nearestEnemy;
    private Camera mainCamera;

    private void Start()
    {
        // Get reference to main camera
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
    }

    private void Update()
    {
        FindNearestEnemy();
        
        if (nearestEnemy != null && Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + shootInterval;
        }
    }

    private void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject enemy in enemies)
        {
            // Check if enemy is visible in camera view
            if (IsEnemyInCameraView(enemy.transform))
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = enemy.transform;
                }
            }
        }

        nearestEnemy = closest;
    }

    private bool IsEnemyInCameraView(Transform enemyTransform)
    {
        if (mainCamera == null) return true; // Fallback if no camera found

        // Convert enemy world position to viewport coordinates
        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(enemyTransform.position);
        
        // Check if enemy is within camera bounds (0-1 range for viewport)
        // Add small buffer to include enemies slightly outside screen
        float buffer = 0.1f; // 10% buffer outside screen edges
        return viewportPosition.x >= -buffer && viewportPosition.x <= 1 + buffer &&
               viewportPosition.y >= -buffer && viewportPosition.y <= 1 + buffer &&
               viewportPosition.z > 0; // Make sure enemy is in front of camera
    }

    private void Shoot()
    {
        if (nearestEnemy == null) return;

        // Calculate direction to enemy
        Vector2 direction = (nearestEnemy.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        Debug.Log($"Shooting at enemy at {nearestEnemy.position}, direction: {direction}, angle: {angle}°");
        
        // Create fireball bullet
        GameObject bullet = CreateFireballBullet(transform.position, direction, angle);
        
        Bullet bulletComponent = bullet.GetComponent<Bullet>();
        if (bulletComponent != null)
        {
            bulletComponent.speed = bulletSpeed;
        }
    }
    
    private GameObject CreateFireballBullet(Vector3 position, Vector2 direction, float angle)
    {
        // Create new fireball bullet from scratch
        GameObject bullet = new GameObject("Fireball Bullet");
        bullet.transform.position = position;
        // Rotate the bullet to face the target direction (so tail trails behind)
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        // Add bullet script and physics
        Bullet bulletComponent = bullet.AddComponent<Bullet>();
        
        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        
        CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.2f;
        
        // Add fireball visual effect (rotated to face direction)
        CreateFireballEffect(bullet);
        
        return bullet;
    }
    
    private void CreateFireballEffect(GameObject bullet)
    {
        Debug.Log($"Attempting to load yfire{fireballType}...");
        
        // Try multiple paths to load the yfire prefab
        GameObject fireballPrefab = null;
        
        string[] attemptPaths = {
            $"PixelFX/yfire{fireballType}",
            $"yfire{fireballType}",
            $"PixelFX_vol1/Pref/yfire{fireballType}",
            $"Pref/yfire{fireballType}"
        };
        
        foreach (string path in attemptPaths)
        {
            fireballPrefab = Resources.Load<GameObject>(path);
            if (fireballPrefab != null)
            {
                Debug.Log($"Successfully loaded fireball from: {path}");
                break;
            }
            else
            {
                Debug.Log($"Failed to load from: {path}");
            }
        }
        
        if (fireballPrefab != null)
        {
            GameObject fireball = Instantiate(fireballPrefab, bullet.transform);
            fireball.transform.localPosition = Vector3.zero;
            fireball.transform.localScale = Vector3.one * 0.5f;
            
            // The yfire sprites face upward by default, so we need to add 90 degrees
            // to make them point in the correct direction toward the enemy
            fireball.transform.rotation = bullet.transform.rotation * Quaternion.Euler(0, 0, 90);
            
            Debug.Log($"Bullet rotation: {bullet.transform.rotation.eulerAngles}, Fireball rotation: {fireball.transform.rotation.eulerAngles}");
            
            // Make sure the fireball is active and visible
            fireball.SetActive(true);
            
            // Get all components and debug them
            Component[] allComponents = fireball.GetComponentsInChildren<Component>();
            Debug.Log($"Fireball has {allComponents.Length} components:");
            foreach (Component comp in allComponents)
            {
                Debug.Log($"- {comp.GetType().Name} on {comp.gameObject.name}");
            }
            
            // Get all SpriteRenderers and make them visible
            SpriteRenderer[] sprites = fireball.GetComponentsInChildren<SpriteRenderer>();
            Debug.Log($"Found {sprites.Length} SpriteRenderer(s):");
            foreach (SpriteRenderer sr in sprites)
            {
                sr.sortingOrder = 10;
                Debug.Log($"  Sprite: {sr.sprite?.name}, Size: {sr.sprite?.rect}, Active: {sr.gameObject.activeInHierarchy}");
            }
            
            // Check for Animator
            Animator animator = fireball.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.enabled = true;
                animator.speed = 5.0f; // Speed up the animation (default is 1.0f)
                Debug.Log($"Animator found and enabled. Controller: {animator.runtimeAnimatorController?.name}, Speed: {animator.speed}");
            }
            else
            {
                Debug.Log("No Animator found on fireball!");
            }
            
            Debug.Log($"PlayerShooter: Created fireball effect using yfire{fireballType}");
        }
        else
        {
            Debug.LogError($"Could not load any yfire{fireballType} prefab from any path! Creating fallback.");
            CreateEnhancedFireEffect(bullet);
        }
    }
    
    private void CreateEnhancedFireEffect(GameObject bullet)
    {
        Debug.Log("Creating enhanced fire effect as fallback...");
        
        // Create a fireball-shaped sprite with animation
        GameObject fireEffect = new GameObject("Enhanced Fire Effect");
        fireEffect.transform.SetParent(bullet.transform, false);
        
        SpriteRenderer sr = fireEffect.AddComponent<SpriteRenderer>();
        
        // Create animated fireball texture
        CreateAnimatedFireSprite(sr);
        
        // Add enhanced animation
        EnhancedFireAnimation animation = fireEffect.AddComponent<EnhancedFireAnimation>();
        
        Debug.Log("Enhanced fire effect created successfully");
    }
    
    private void CreateAnimatedFireSprite(SpriteRenderer sr)
    {
        // Create a more fireball-like sprite
        Texture2D fireTexture = new Texture2D(64, 32);
        Color[] colors = new Color[64 * 32];
        
        for (int x = 0; x < 64; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float progress = (float)x / 64f; // 0 = front, 1 = back
                
                if (progress < 0.3f) // Fireball head
                {
                    Vector2 center = new Vector2(10, 16);
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance <= 12f)
                    {
                        float intensity = 1f - (distance / 12f);
                        colors[y * 64 + x] = new Color(1f, 0.8f, 0.2f, intensity); // Bright yellow-orange
                    }
                    else
                    {
                        colors[y * 64 + x] = Color.clear;
                    }
                }
                else // Tail section
                {
                    float tailProgress = (progress - 0.3f) / 0.7f; // 0 to 1 along tail
                    float centerY = 16f + Mathf.Sin(tailProgress * Mathf.PI * 2) * 2f; // Wavy tail
                    float distance = Mathf.Abs(y - centerY);
                    float maxWidth = (1f - tailProgress) * 8f; // Taper tail
                    
                    if (distance <= maxWidth)
                    {
                        float intensity = (1f - tailProgress) * (1f - (distance / maxWidth));
                        float red = 1f;
                        float green = 0.3f + (1f - tailProgress) * 0.5f;
                        float blue = 0f;
                        colors[y * 64 + x] = new Color(red, green, blue, intensity);
                    }
                    else
                    {
                        colors[y * 64 + x] = Color.clear;
                    }
                }
            }
        }
        
        fireTexture.SetPixels(colors);
        fireTexture.Apply();
        
        Sprite fireSprite = Sprite.Create(fireTexture, new Rect(0, 0, 64, 32), new Vector2(0.15f, 0.5f));
        sr.sprite = fireSprite;
        sr.sortingOrder = 10;
    }
    
    private GameObject FindFireballPrefabInProject()
    {
        // Try to find sidefire prefabs in the project
        string[] prefabPaths = {
            $"Assets/PixelFX_vol1/Pref/sidefire{fireballType}.prefab",
            $"PixelFX_vol1/Pref/sidefire{fireballType}",
            $"sidefire{fireballType}"
        };
        
        foreach (string path in prefabPaths)
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
            {
                Debug.Log($"Found fireball prefab at: {path}");
                return prefab;
            }
        }
        
        return null;
    }
    
    private void CreateSimpleFireEffect(GameObject bullet)
    {
        // Simple fallback effect (only used if PixelFX not found)
        GameObject fireEffect = new GameObject("Simple Fire Effect");
        fireEffect.transform.SetParent(bullet.transform, false);
        
        SpriteRenderer sr = fireEffect.AddComponent<SpriteRenderer>();
        
        // Create a more visible fire sprite
        Texture2D fireTexture = new Texture2D(32, 16); // Make it wider for fireball shape
        Color[] colors = new Color[32 * 16];
        
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                // Create a fireball shape - wider at the front, tapered at the back
                float frontIntensity = 1f;
                float backIntensity = 0f;
                
                if (x < 20) // Front part of fireball
                {
                    float distanceFromCenter = Vector2.Distance(new Vector2(x, y), new Vector2(10, 8));
                    if (distanceFromCenter <= 7f)
                    {
                        float intensity = 1f - (distanceFromCenter / 7f);
                        colors[y * 32 + x] = new Color(1f, 0.7f, 0f, intensity); // Bright orange
                    }
                    else
                    {
                        colors[y * 32 + x] = Color.clear;
                    }
                }
                else // Tail part
                {
                    float tailProgress = (x - 20f) / 12f; // 0 to 1 from start to end of tail
                    float distanceFromCenter = Mathf.Abs(y - 8);
                    float maxWidth = (1f - tailProgress) * 4f; // Taper the tail
                    
                    if (distanceFromCenter <= maxWidth)
                    {
                        float intensity = (1f - tailProgress) * (1f - (distanceFromCenter / maxWidth));
                        colors[y * 32 + x] = new Color(1f, 0.3f, 0f, intensity); // Darker tail
                    }
                    else
                    {
                        colors[y * 32 + x] = Color.clear;
                    }
                }
            }
        }
        
        fireTexture.SetPixels(colors);
        fireTexture.Apply();
        
        Sprite fireSprite = Sprite.Create(fireTexture, new Rect(0, 0, 32, 16), new Vector2(0.3f, 0.5f)); // Pivot at front
        sr.sprite = fireSprite;
        sr.sortingOrder = 10; // High sorting order
        
        // Add simple animation
        SimpleFireAnimation animation = fireEffect.AddComponent<SimpleFireAnimation>();
        
        Debug.Log("PlayerShooter: Created enhanced simple fire effect as fallback");
    }
}