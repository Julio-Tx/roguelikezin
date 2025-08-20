using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Joystick joystick;

    [Header("Animation Settings")]
    [SerializeField] private float floatAmplitude = 0.05f; // Decreased from 0.1f to 0.05f - smaller floating height
    [SerializeField] private float floatSpeed = 6f; // Increased from 4f to 6f - even faster floating

    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer spriteRenderer;
    private GameObject spriteObject; // Separate sprite object for floating
    private float floatTimer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Create a separate child object for the sprite
        CreateSpriteObject();
        
        // Load custom player sprite
        LoadCustomSprite();
    }

    private void Update()
    {
        // Get input from joystick
        movement.x = joystick.Horizontal;
        movement.y = joystick.Vertical;

        // Update floating animation for sprite only
        UpdateFloatingAnimation();
    }

    private void FixedUpdate()
    {
        // Move the player (this doesn't affect the sprite floating)
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);

        // Only flip horizontally based on movement direction
        if (movement.x != 0)
        {
            spriteRenderer.flipX = movement.x < 0; // Flip when moving left
        }
    }

    private void CreateSpriteObject()
    {
        // Create a child object that will hold the sprite
        spriteObject = new GameObject("PlayerSprite");
        spriteObject.transform.parent = transform;
        spriteObject.transform.localPosition = Vector3.zero;
        
        // Move the sprite renderer to the child object
        spriteRenderer = spriteObject.AddComponent<SpriteRenderer>();
    }

    private void LoadCustomSprite()
    {
        // Load player sprite from Resources folder
        Texture2D playerTexture = Resources.Load<Texture2D>("Player/player"); // Replace "player" with your PNG filename
        
        if (playerTexture != null)
        {
            // Create sprite from texture with smaller size
            Sprite playerSprite = Sprite.Create(
                playerTexture, 
                new Rect(0, 0, playerTexture.width, playerTexture.height), 
                new Vector2(0.5f, 0.5f),
                1500f // Make player even smaller
            );
            
            // Apply the sprite
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = playerSprite;
            }
            
            Debug.Log("Custom player sprite loaded successfully!");
        }
        else
        {
            Debug.LogError("Could not load player sprite from Resources/Player/player.png. Make sure the file exists!");
        }
    }

    private void UpdateFloatingAnimation()
    {
        // Update the floating timer (always floating now with faster speed)
        floatTimer += Time.deltaTime * floatSpeed;
        
        // Calculate the floating offset
        float floatOffset = Mathf.Sin(floatTimer) * floatAmplitude;
        
        // Apply floating animation ONLY to the sprite object, not the player's position
        if (spriteObject != null)
        {
            spriteObject.transform.localPosition = new Vector3(0, floatOffset, 0);
        }
    }
}