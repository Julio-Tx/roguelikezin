using UnityEngine;
using UnityEngine.UI;

public class SimpleXPDisplay : MonoBehaviour
{
    private Text displayText;
    private PlayerLevel playerLevel;
    
    void Start()
    {
        CreateSimpleDisplay();
        FindPlayerLevel();
    }
    
    void CreateSimpleDisplay()
    {
        // Create a simple text display in the center of screen
        GameObject textObj = new GameObject("Simple XP Display");
        textObj.transform.SetParent(FindOrCreateCanvas().transform, false);
        
        // Position in center-top of screen
        RectTransform rectTransform = textObj.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 1f);
        rectTransform.anchorMax = new Vector2(0.5f, 1f);
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.anchoredPosition = new Vector2(0, -50); // 50 pixels from top
        rectTransform.sizeDelta = new Vector2(800, 120); // Much larger size
        
        // Add text component with visible styling
        displayText = textObj.AddComponent<Text>();
        displayText.text = "Level 1 - 0/5 XP";
        displayText.fontSize = 120; // Much larger font size
        displayText.fontStyle = FontStyle.Bold;
        displayText.color = Color.yellow; // Bright yellow for visibility
        displayText.alignment = TextAnchor.MiddleCenter;
        displayText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        // Add outline for better visibility
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(6, 6); // Thick outline
        
        Debug.Log("SimpleXPDisplay: Created simple XP display in center-top of screen");
    }
    
    void FindPlayerLevel()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel != null)
            {
                playerLevel.OnXPChanged.AddListener(UpdateDisplay);
                playerLevel.OnLevelUp.AddListener(OnLevelUp);
                
                // Initial update
                UpdateDisplay(playerLevel.CurrentXP, playerLevel.RequiredXP, playerLevel.CurrentLevel);
            }
        }
    }
    
    void UpdateDisplay(int currentXP, int requiredXP, int level)
    {
        if (displayText != null)
        {
            displayText.text = $"Level {level} - {currentXP}/{requiredXP} XP";
            Debug.Log($"SimpleXPDisplay: Updated to '{displayText.text}'");
        }
    }
    
    void OnLevelUp(int newLevel)
    {
        Debug.Log($"SimpleXPDisplay: LEVEL UP to {newLevel}!");
        
        // Flash effect
        if (displayText != null)
        {
            displayText.color = Color.green;
            Invoke("ResetColor", 1f);
        }
    }
    
    void ResetColor()
    {
        if (displayText != null)
        {
            displayText.color = Color.yellow;
        }
    }
    
    Canvas FindOrCreateCanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Simple Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        return canvas;
    }
    
    void OnDestroy()
    {
        if (playerLevel != null)
        {
            playerLevel.OnXPChanged.RemoveListener(UpdateDisplay);
            playerLevel.OnLevelUp.RemoveListener(OnLevelUp);
        }
    }
}