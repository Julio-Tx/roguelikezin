using UnityEngine;

public class EnhancedFireAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float flickerSpeed = 15f;
    [SerializeField] private float scaleVariation = 0.3f;
    [SerializeField] private float colorVariation = 0.4f;
    [SerializeField] private float rotationVariation = 5f;
    
    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    private Color originalColor;
    private float animationTimer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalScale = transform.localScale;
            originalColor = spriteRenderer.color;
        }
    }
    
    void Update()
    {
        if (spriteRenderer == null) return;
        
        animationTimer += Time.deltaTime * flickerSpeed;
        
        // Animate scale for flickering effect
        float scaleFlicker = 1f + Mathf.Sin(animationTimer) * scaleVariation;
        transform.localScale = originalScale * scaleFlicker;
        
        // Animate color for fire effect
        float colorFlicker1 = 1f + Mathf.Sin(animationTimer * 1.3f) * colorVariation;
        float colorFlicker2 = 1f + Mathf.Sin(animationTimer * 0.7f) * colorVariation * 0.5f;
        
        Color newColor = originalColor;
        newColor.r = Mathf.Clamp01(originalColor.r * colorFlicker1);
        newColor.g = Mathf.Clamp01(originalColor.g * colorFlicker2);
        newColor.b = Mathf.Clamp01(originalColor.b * 0.5f);
        
        spriteRenderer.color = newColor;
        
        // Small rotation variation for more dynamic look
        float rotationFlicker = Mathf.Sin(animationTimer * 2f) * rotationVariation;
        transform.localRotation = Quaternion.Euler(0, 0, rotationFlicker);
    }
}