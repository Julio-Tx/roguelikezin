using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private float shootInterval = 1f;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private int fireballType = 4; // 1-5, which sidefire prefab to use
    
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
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        // Add bullet script and physics
        bullet.AddComponent<Bullet>();
        
        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        
        CircleCollider2D collider = bullet.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.2f;
        
        // Try to load and create fireball effect
        CreateFireballEffect(bullet);
        
        return bullet;
    }
    
    private void CreateFireballEffect(GameObject bullet)
    {
        // Try to load the specified sidefire prefab
        string prefabPath = $"sidefire{fireballType}";
        GameObject fireballPrefab = Resources.Load<GameObject>(prefabPath);
        
        if (fireballPrefab == null)
        {
            // Try loading from PixelFX_vol1 folder
            fireballPrefab = Resources.Load<GameObject>($"PixelFX_vol1/Pref/sidefire{fireballType}");
        }
        
        if (fireballPrefab == null)
        {
            // Try to find it in the project manually
            fireballPrefab = FindFireballPrefabInProject();
        }
        
        if (fireballPrefab != null)
        {
            GameObject fireball = Instantiate(fireballPrefab, bullet.transform);
            fireball.transform.localPosition = Vector3.zero;
            fireball.transform.localScale = Vector3.one * 0.3f; // Small size for bullets
            fireball.transform.localRotation = Quaternion.identity;
            
            // The PixelFX sprites already have tails built-in, so no need to add more effects
            Debug.Log($"PlayerShooter: Created fireball effect using sidefire{fireballType} (with built-in pixelated tail)");
        }
        else
        {
            Debug.LogWarning($"PlayerShooter: Could not load sidefire{fireballType} prefab. Creating simple effect.");
            CreateSimpleFireEffect(bullet);
        }
    }
    
    private void AddTrailEffect(GameObject bullet)
    {
        // Add a TrailRenderer for the comet tail effect
        TrailRenderer trail = bullet.AddComponent<TrailRenderer>();
        
        // Configure trail appearance
        trail.time = 0.3f; // How long the trail lasts
        trail.startWidth = 0.2f; // Width at bullet
        trail.endWidth = 0.02f; // Width at tail end
        trail.minVertexDistance = 0.1f; // Smoothness
        
        // Create gradient for fire trail colors
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(Color.yellow, 0.0f),    // Start: bright yellow
                new GradientColorKey(Color.red, 0.5f),       // Middle: red
                new GradientColorKey(Color.black, 1.0f)      // End: black/fade
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1.0f, 0.0f),           // Start: fully opaque
                new GradientAlphaKey(0.8f, 0.5f),           // Middle: semi-transparent
                new GradientAlphaKey(0.0f, 1.0f)            // End: fully transparent
            }
        );
        trail.colorGradient = gradient;
        
        // Make sure trail renders behind bullet
        trail.sortingOrder = -1;
        trail.material = CreateTrailMaterial();
        
        Debug.Log("PlayerShooter: Added trail effect for fireball tail");
    }
    
    private Material CreateTrailMaterial()
    {
        // Create a simple material for the trail
        Material trailMat = new Material(Shader.Find("Sprites/Default"));
        trailMat.color = Color.white;
        return trailMat;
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
        // Create a simple animated fire effect
        GameObject fireEffect = new GameObject("Simple Fire Effect");
        fireEffect.transform.SetParent(bullet.transform, false);
        
        SpriteRenderer sr = fireEffect.AddComponent<SpriteRenderer>();
        
        // Create a simple fire sprite
        Texture2D fireTexture = new Texture2D(16, 16);
        Color[] colors = new Color[16 * 16];
        
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                float distanceFromCenter = Vector2.Distance(new Vector2(x, y), new Vector2(8, 8));
                if (distanceFromCenter <= 6f)
                {
                    float intensity = 1f - (distanceFromCenter / 6f);
                    colors[y * 16 + x] = new Color(1f, intensity * 0.5f, 0f, intensity); // Fire colors
                }
                else
                {
                    colors[y * 16 + x] = Color.clear;
                }
            }
        }
        
        fireTexture.SetPixels(colors);
        fireTexture.Apply();
        
        Sprite fireSprite = Sprite.Create(fireTexture, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f));
        sr.sprite = fireSprite;
        sr.sortingOrder = 1;
        
        // Add simple animation
        SimpleFireAnimation animation = fireEffect.AddComponent<SimpleFireAnimation>();
        
        // Add trail effect even for simple fire
        AddTrailEffect(bullet);
        
        Debug.Log("PlayerShooter: Created simple fire effect as fallback");
    }
    
    private void CreateEnhancedFireEffect(GameObject bullet)
    {
        // Create enhanced fire effect with better tail
        CreateSimpleFireEffect(bullet);
        
        // Add particle-like trail effect
        CreateParticleTrail(bullet);
    }
    
    private void CreateParticleTrail(GameObject bullet)
    {
        // Create multiple small fire sprites that follow the bullet for a trail effect
        for (int i = 0; i < 3; i++)
        {
            GameObject trailParticle = new GameObject($"Trail Particle {i}");
            trailParticle.transform.SetParent(bullet.transform, false);
            trailParticle.transform.localPosition = new Vector3(-0.2f * (i + 1), 0, 0); // Behind bullet
            
            SpriteRenderer sr = trailParticle.AddComponent<SpriteRenderer>();
            
            // Create smaller, more transparent trail sprites
            Texture2D trailTexture = new Texture2D(8, 8);
            Color[] colors = new Color[8 * 8];
            
            float alpha = 0.8f / (i + 1); // Fade out towards the back
            
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(4, 4));
                    if (distance <= 3f)
                    {
                        float intensity = (1f - (distance / 3f)) * alpha;
                        colors[y * 8 + x] = new Color(1f, 0.3f, 0f, intensity);
                    }
                    else
                    {
                        colors[y * 8 + x] = Color.clear;
                    }
                }
            }
            
            trailTexture.SetPixels(colors);
            trailTexture.Apply();
            
            Sprite trailSprite = Sprite.Create(trailTexture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f));
            sr.sprite = trailSprite;
            sr.sortingOrder = -i; // Behind main fire
            
            // Add animation with delay
            SimpleFireAnimation animation = trailParticle.AddComponent<SimpleFireAnimation>();
        }
        
        Debug.Log("PlayerShooter: Created particle trail effect");
    }
}