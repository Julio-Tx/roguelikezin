using UnityEngine;

public class JoystickPositioner : MonoBehaviour
{
    private void Start()
    {
        // Get the RectTransform component
        RectTransform rectTransform = GetComponent<RectTransform>();
        
        // Set anchor to bottom center
        rectTransform.anchorMin = new Vector2(0.5f, 0f);
        rectTransform.anchorMax = new Vector2(0.5f, 0f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        
        // Set position (adjust Y value as needed)
        rectTransform.anchoredPosition = new Vector2(0f, 200f);
        
        // Set size (adjust as needed)
        rectTransform.sizeDelta = new Vector2(200f, 200f);
    }
}