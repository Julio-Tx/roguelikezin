using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text levelText;
    [SerializeField] private Text xpText;
    [SerializeField] private Slider xpBar;
    [SerializeField] private Canvas uiCanvas;

    [Header("UI Settings")]
    [SerializeField] private Vector2 panelPosition = new Vector2(20, -20); // Top left with padding
    [SerializeField] private Vector2 panelSize = new Vector2(500, 160); // Much larger size for bigger text

    private PlayerLevel playerLevel;
    private GameObject uiPanel;

    private void Start()
    {
        Debug.Log("PlayerUI: Starting UI creation...");
        
        // Find PlayerLevel component
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Debug.Log("PlayerUI: Found player GameObject");
            playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel != null)
            {
                Debug.Log("PlayerUI: Found PlayerLevel component");
                // Subscribe to XP changes
                playerLevel.OnXPChanged.AddListener(UpdateUI);
                playerLevel.OnLevelUp.AddListener(OnLevelUp);
            }
            else
            {
                Debug.LogError("PlayerUI: PlayerLevel component not found on player!");
            }
        }
        else
        {
            Debug.LogError("PlayerUI: Player GameObject not found! Make sure it has the 'Player' tag");
        }

        // Create UI if it doesn't exist
        CreateUI();
        
        // Initial UI update
        if (playerLevel != null)
        {
            UpdateUI(playerLevel.CurrentXP, playerLevel.RequiredXP, playerLevel.CurrentLevel);
        }
        else
        {
            // Show default values if no PlayerLevel found
            UpdateUI(0, 5, 1);
        }
        
        Debug.Log("PlayerUI: UI setup complete");
        
        // Debug UI visibility
        DebugUIVisibility();
        
        // Force UI to be visible
        ForceUIVisible();
    }

    private void CreateUI()
    {
        // Find or create canvas
        if (uiCanvas == null)
        {
            uiCanvas = FindObjectOfType<Canvas>();
            if (uiCanvas == null)
            {
                GameObject canvasObj = new GameObject("UI Canvas");
                uiCanvas = canvasObj.AddComponent<Canvas>();
                uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                uiCanvas.sortingOrder = 100;
                
                // Add CanvasScaler for mobile support
                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; // Changed from ScaleWithScreenSize
                scaler.scaleFactor = 1f; // Use 1:1 pixel scaling
                
                Debug.Log("PlayerUI: Created canvas with ConstantPixelSize scaling");
                
                canvasObj.AddComponent<GraphicRaycaster>();
            }
        }

        // Create main panel
        uiPanel = new GameObject("XP Panel");
        uiPanel.transform.SetParent(uiCanvas.transform, false);
        
        RectTransform panelRect = uiPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1); // Top left anchor
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = panelPosition;
        panelRect.sizeDelta = panelSize;

        // Add background with more visible color
        Image panelBg = uiPanel.AddComponent<Image>();
        panelBg.color = new Color(0, 0, 0, 0.8f); // More opaque black background
        panelBg.raycastTarget = false;
        
        Debug.Log($"PlayerUI: Created panel at position {panelRect.anchoredPosition} with size {panelRect.sizeDelta}");

        // Create level text
        CreateLevelText();
        
        // Create XP bar
        CreateXPBar();
        
        // Create XP text
        CreateXPText();
    }

    private void CreateLevelText()
    {
        GameObject levelObj = new GameObject("Level Text");
        levelObj.transform.SetParent(uiPanel.transform, false);
        
        RectTransform levelRect = levelObj.AddComponent<RectTransform>();
        levelRect.anchorMin = new Vector2(0, 0.6f);
        levelRect.anchorMax = new Vector2(1, 1);
        levelRect.offsetMin = new Vector2(10, 0);
        levelRect.offsetMax = new Vector2(-10, -5);
        
        levelText = levelObj.AddComponent<Text>();
        levelText.text = "Level 1";
        levelText.fontSize = 72; // Increased from 48 to 72 - much larger
        levelText.fontStyle = FontStyle.Bold;
        levelText.color = Color.white; // Ensure it's white, not yellow
        levelText.alignment = TextAnchor.MiddleLeft;
        levelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        // Add outline for better visibility
        Outline outline = levelObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(4, 4); // Increased outline thickness
        
        Debug.Log($"PlayerUI: Created level text: '{levelText.text}' with fontSize {levelText.fontSize}");
    }

    private void CreateXPBar()
    {
        GameObject xpBarObj = new GameObject("XP Bar");
        xpBarObj.transform.SetParent(uiPanel.transform, false);
        
        RectTransform barRect = xpBarObj.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 0.2f);
        barRect.anchorMax = new Vector2(1, 0.5f);
        barRect.offsetMin = new Vector2(10, 0);
        barRect.offsetMax = new Vector2(-10, 0);
        
        xpBar = xpBarObj.AddComponent<Slider>();
        xpBar.minValue = 0;
        xpBar.maxValue = 1;
        xpBar.value = 0;
        
        // Create background
        GameObject background = new GameObject("Background");
        background.transform.SetParent(xpBarObj.transform, false);
        RectTransform bgRect = background.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        xpBar.targetGraphic = bgImage;
        
        // Create fill area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(xpBarObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = Vector2.zero;
        fillAreaRect.offsetMax = Vector2.zero;
        
        // Create fill
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.3f, 0.8f, 1f, 1f); // Blue XP bar
        
        xpBar.fillRect = fillRect;
        xpBar.handleRect = null; // No handle needed
        
        Debug.Log($"PlayerUI: Created XP bar with value: {xpBar.value}");
    }

    private void CreateXPText()
    {
        GameObject xpTextObj = new GameObject("XP Text");
        xpTextObj.transform.SetParent(uiPanel.transform, false);
        
        RectTransform xpTextRect = xpTextObj.AddComponent<RectTransform>();
        xpTextRect.anchorMin = new Vector2(0, 0);
        xpTextRect.anchorMax = new Vector2(1, 0.4f);
        xpTextRect.offsetMin = new Vector2(10, 5);
        xpTextRect.offsetMax = new Vector2(-10, 0);
        
        xpText = xpTextObj.AddComponent<Text>();
        xpText.text = "0 / 5 XP";
        xpText.fontSize = 36; // Increased from 24 to 36
        xpText.color = Color.white; // Ensure it's white
        xpText.alignment = TextAnchor.MiddleLeft;
        xpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        // Add outline for better visibility
        Outline xpOutline = xpTextObj.AddComponent<Outline>();
        xpOutline.effectColor = Color.black;
        xpOutline.effectDistance = new Vector2(3, 3); // Increased outline thickness
        
        Debug.Log($"PlayerUI: Created XP text: '{xpText.text}' with fontSize {xpText.fontSize}");
    }

    private void UpdateUI(int currentXP, int requiredXP, int level)
    {
        Debug.Log($"PlayerUI: Updating UI - Level: {level}, XP: {currentXP}/{requiredXP}");
        
        if (levelText != null)
        {
            levelText.text = $"Level {level}";
            Debug.Log($"PlayerUI: Updated level text to: {levelText.text}");
        }
        else
        {
            Debug.LogError("PlayerUI: levelText is null!");
        }
        
        if (xpText != null)
        {
            xpText.text = $"{currentXP} / {requiredXP} XP";
            Debug.Log($"PlayerUI: Updated XP text to: {xpText.text}");
        }
        else
        {
            Debug.LogError("PlayerUI: xpText is null!");
        }
        
        if (xpBar != null)
        {
            float progress = (float)currentXP / requiredXP;
            xpBar.value = progress;
            Debug.Log($"PlayerUI: Updated XP bar to: {progress * 100f:F1}%");
        }
        else
        {
            Debug.LogError("PlayerUI: xpBar is null!");
        }
    }

    private void DebugUIVisibility()
    {
        Debug.Log("=== PlayerUI Visibility Debug ===");
        
        if (uiPanel != null)
        {
            Debug.Log($"UI Panel - Active: {uiPanel.activeInHierarchy}, Position: {uiPanel.transform.position}");
            
            if (levelText != null)
                Debug.Log($"Level Text - Active: {levelText.gameObject.activeInHierarchy}, Text: '{levelText.text}'");
            
            if (xpText != null)
                Debug.Log($"XP Text - Active: {xpText.gameObject.activeInHierarchy}, Text: '{xpText.text}'");
            
            if (xpBar != null)
                Debug.Log($"XP Bar - Active: {xpBar.gameObject.activeInHierarchy}, Value: {xpBar.value}");
            
            if (uiCanvas != null)
                Debug.Log($"Canvas - Active: {uiCanvas.gameObject.activeInHierarchy}, Render Mode: {uiCanvas.renderMode}");
        }
        else
        {
            Debug.LogError("UI Panel is null!");
        }
        
        Debug.Log("=== End UI Debug ===");
    }

    // Force UI to be visible and properly positioned
    private void ForceUIVisible()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(true);
            
            // Ensure panel is on top
            uiPanel.transform.SetAsLastSibling();
            
            // Force canvas to be visible
            if (uiCanvas != null)
            {
                uiCanvas.gameObject.SetActive(true);
                uiCanvas.sortingOrder = 1000; // Very high sorting order
                
                Debug.Log($"PlayerUI: Forced canvas active with sorting order {uiCanvas.sortingOrder}");
            }
            
            // Force all child UI elements to be active
            if (levelText != null) levelText.gameObject.SetActive(true);
            if (xpText != null) xpText.gameObject.SetActive(true);
            if (xpBar != null) xpBar.gameObject.SetActive(true);
            
            Debug.Log("PlayerUI: Forced all UI elements to be visible");
        }
    }

    private void OnLevelUp(int newLevel)
    {
        // Add level up visual effect here if desired
        Debug.Log($"UI: Player reached level {newLevel}!");
        
        // You could add animations, particles, etc. here
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (playerLevel != null)
        {
            playerLevel.OnXPChanged.RemoveListener(UpdateUI);
            playerLevel.OnLevelUp.RemoveListener(OnLevelUp);
        }
    }
    
    // Method to test UI visibility (can be called from inspector or other scripts)
    [ContextMenu("Test UI Visibility")]
    public void TestUIVisibility()
    {
        DebugUIVisibility();
        
        // Force update UI with test values
        UpdateUI(3, 10, 2);
        
        // Make sure UI panel is visible
        if (uiPanel != null)
        {
            uiPanel.SetActive(true);
            Debug.Log("PlayerUI: Forced UI panel to be active");
        }
    }
    
    // Method to force recreate UI (useful for debugging)
    [ContextMenu("Recreate UI")]
    public void RecreateUI()
    {
        if (uiPanel != null)
        {
            DestroyImmediate(uiPanel);
        }
        
        CreateUI();
        UpdateUI(0, 5, 1);
        Debug.Log("PlayerUI: UI recreated successfully");
    }
}