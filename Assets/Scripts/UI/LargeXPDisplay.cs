using UnityEngine;
using UnityEngine.UI;

public class LargeXPDisplay : MonoBehaviour
{
    private Text bigText;
    private PlayerLevel playerLevel;
    
    void Start()
    {
        Debug.Log("LargeXPDisplay: Starting...");
        CreateMassiveUI();
        FindPlayerLevel();
        
        // Force initial display
        Invoke("ForceDisplay", 0.1f);
    }
    
    void ForceDisplay()
    {
        if (bigText != null)
        {
            bigText.text = "LEVEL 1 - 0/5 XP";
            bigText.gameObject.SetActive(true);
            Debug.Log("LargeXPDisplay: Forced display active");
        }
    }
    
    void CreateMassiveUI()
    {
        // Create canvas with no scaling issues
        GameObject canvasObj = new GameObject("Large XP Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 2000; // Very high priority
        
        // NO CANVAS SCALER - use raw pixels
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // Create text object
        GameObject textObj = new GameObject("Massive XP Text");
        textObj.transform.SetParent(canvas.transform, false);
        
        // Position at top center, use screen coordinates directly
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0, -100); // 100 pixels from top
        rect.sizeDelta = new Vector2(1000, 200); // Very large area
        
        // Create text with massive font
        bigText = textObj.AddComponent<Text>();
        bigText.text = "LEVEL 1 - 0/5 XP";
        bigText.fontSize = 200; // MASSIVE font size
        bigText.fontStyle = FontStyle.Bold;
        bigText.color = Color.cyan; // Bright cyan color
        bigText.alignment = TextAnchor.MiddleCenter;
        bigText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        // Massive outline
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(10, 10);
        
        // Make sure everything is active
        canvasObj.SetActive(true);
        textObj.SetActive(true);
        
        Debug.Log($"LargeXPDisplay: Created MASSIVE UI text with fontSize {bigText.fontSize} - Canvas active: {canvasObj.activeInHierarchy}, Text active: {textObj.activeInHierarchy}");
    }
    
    void FindPlayerLevel()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel != null)
            {
                playerLevel.OnXPChanged.AddListener(UpdateMassiveDisplay);
                UpdateMassiveDisplay(playerLevel.CurrentXP, playerLevel.RequiredXP, playerLevel.CurrentLevel);
            }
        }
    }
    
    void UpdateMassiveDisplay(int currentXP, int requiredXP, int level)
    {
        if (bigText != null)
        {
            bigText.text = $"LEVEL {level} - {currentXP}/{requiredXP} XP";
            Debug.Log($"LargeXPDisplay: Updated to '{bigText.text}' with fontSize {bigText.fontSize}");
        }
    }
    
    void OnDestroy()
    {
        if (playerLevel != null)
        {
            playerLevel.OnXPChanged.RemoveListener(UpdateMassiveDisplay);
        }
    }
}