using UnityEngine;

public class SimpleFireAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float flickerSpeed = 10f;
    [SerializeField] private float scaleVariation = 0.2f;
    [SerializeField] private float colorVariation = 0.3f;
    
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
        float colorFlicker = 1f + Mathf.Sin(animationTimer * 1.5f) * colorVariation;
        Color newColor = originalColor;
        newColor.g = Mathf.Clamp01(originalColor.g * colorFlicker);
        newColor.b = Mathf.Clamp01(originalColor.b * colorFlicker * 0.5f);
        
        spriteRenderer.color = newColor;
    }
}