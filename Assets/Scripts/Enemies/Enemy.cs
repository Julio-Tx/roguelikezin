using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private int maxHealth;
    private int currentHealth;

    [Header("Size Settings")]
    [SerializeField] private float minSize = 0.6f;
    [SerializeField] private float maxSize = 1.5f;

    [Header("XP Settings")]
    [SerializeField] private GameObject xpOrbPrefab;

    private Transform player;
    private Rigidbody2D rb;
    private TextMesh healthText;
    private SpriteRenderer spriteRenderer;

    // Shapes we'll create at runtime
    private static readonly string[] shapeNames = new string[] 
    {
        "Square",
        "Circle",
        "Triangle",
        "Diamond",
        "Hexagon"
    };

    // Array of possible colors
    private static readonly Color[] possibleColors = new Color[]
    {
        Color.red,
        new Color(1f, 0.5f, 0f),  // Orange
        Color.yellow,
        Color.green,
        new Color(0.5f, 0f, 1f),  // Purple
        new Color(1f, 0.5f, 0.5f), // Pink
        new Color(0f, 1f, 1f),    // Cyan
    };

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Enemy: Player not found! Make sure Player has the 'Player' tag");
        }

        // Set random initial health between 1 and 5
        maxHealth = Random.Range(1, 6);
        currentHealth = maxHealth;

        // Set random appearance
        if (spriteRenderer == null)
        {
            Debug.LogError("Enemy: No SpriteRenderer found!");
            return;
        }

        // Set random color
        Color randomColor = possibleColors[Random.Range(0, possibleColors.Length)];
        spriteRenderer.color = randomColor;
            
        // Choose random shape
        string selectedShape = shapeNames[Random.Range(0, shapeNames.Length)];

        // Create the shape
        switch (selectedShape)
        {
            case "Triangle":
                CreateRegularPolygon(3);
                break;
            case "Square":
                // Keep default square sprite
                break;
            case "Diamond":
                spriteRenderer.enabled = true; // Ensure sprite is visible
                transform.rotation = Quaternion.Euler(0, 0, 45);
                break;
            case "Hexagon":
                CreateRegularPolygon(6);
                break;
            case "Circle":
                spriteRenderer.enabled = true; // Ensure sprite is visible
                // Create a circle using polygon
                CreateRegularPolygon(30); // Using 30 sides to make it look like a circle
                break;
        }

        // Shape created

        // Set size based on initial HP
        float sizeRatio = (float)(maxHealth - 1) / 4f; // 1 HP = smallest, 5 HP = largest
        float newSize = Mathf.Lerp(minSize, maxSize, sizeRatio);
        transform.localScale = new Vector3(newSize, newSize, 1f);

        // Create health text
        GameObject textObj = new GameObject("HealthText");
        textObj.transform.parent = transform;
        textObj.transform.localPosition = Vector3.zero;
        
        healthText = textObj.AddComponent<TextMesh>();
        healthText.alignment = TextAlignment.Center;
        healthText.anchor = TextAnchor.MiddleCenter;
        healthText.fontSize = 40;
        healthText.characterSize = 0.1f;
        healthText.color = Color.white;
        healthText.GetComponent<MeshRenderer>().sortingOrder = 1;
        
        UpdateHealthDisplay();
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            // Calculate direction to player
            Vector2 direction = (player.position - transform.position).normalized;
            
            // Move towards player
            Vector2 newPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);

            // Rotate towards player
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rb.rotation = angle;
            
            // Debug line to see if enemy is targeting player
            Debug.DrawLine(transform.position, player.position, Color.red);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= Mathf.RoundToInt(damageAmount);
        UpdateHealthDisplay();
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Drop XP orb based on enemy's max health
        DropXPOrb();
        
        // Destroy enemy
        Destroy(gameObject);
    }

    private void DropXPOrb()
    {
        // Create XP orb prefab if not assigned
        if (xpOrbPrefab == null)
        {
            CreateXPOrbPrefab();
        }

        // Create XP orb at enemy position
        GameObject xpOrb = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
        
        // Set XP value based on enemy's max health
        XPOrb orbComponent = xpOrb.GetComponent<XPOrb>();
        if (orbComponent != null)
        {
            orbComponent.SetXPValue(maxHealth); // XP = enemy's max HP
        }
    }

    private void CreateXPOrbPrefab()
    {
        // Create a simple XP orb prefab at runtime
        xpOrbPrefab = new GameObject("XPOrb");
        xpOrbPrefab.AddComponent<XPOrb>();
        
        // Add a simple circle collider for collection
        CircleCollider2D collider = xpOrbPrefab.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.3f;
    }

    private void UpdateHealthDisplay()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }
    }

    private void CreateRegularPolygon(int sides)
    {
        // Create vertices for the shape
        Vector3[] vertices = new Vector3[sides + 1];
        vertices[0] = Vector3.zero; // Center point
        
        float angleStep = 360f / sides;
        for (int i = 0; i < sides; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 0.5f;
        }

        // Create triangles (indices)
        int[] triangles = new int[sides * 3];
        for (int i = 0; i < sides; i++)
        {
            triangles[i * 3] = 0; // Center point
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2 > sides ? 1 : i + 2;
        }

        // Create mesh
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        // Create a new GameObject for the shape
        GameObject shapeObj = new GameObject(sides + "-gon");
        shapeObj.transform.parent = transform;
        shapeObj.transform.localPosition = Vector3.zero;
        
        // Add MeshFilter and MeshRenderer
        MeshFilter meshFilter = shapeObj.AddComponent<MeshFilter>();
        meshFilter.mesh = mesh;
        MeshRenderer meshRenderer = shapeObj.AddComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.material.color = spriteRenderer.color;

        // Add collider
        PolygonCollider2D collider = shapeObj.AddComponent<PolygonCollider2D>();
        Vector2[] points = new Vector2[sides];
        for (int i = 0; i < sides; i++)
        {
            points[i] = vertices[i + 1];
        }
        collider.points = points;

        // Hide the original sprite
        spriteRenderer.enabled = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}