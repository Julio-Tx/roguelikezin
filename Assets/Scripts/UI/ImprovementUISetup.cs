using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Reflection;

public class ImprovementUISetup : MonoBehaviour
{
    [Header("Auto-Setup Improvement UI")]
    [SerializeField] private bool createUIOnStart = true;
    
    private void Start()
    {
        Debug.Log("ImprovementUISetup: Starting...");
        if (createUIOnStart)
        {
            Debug.Log("ImprovementUISetup: Creating UI on start");
            CreateImprovementUI();
        }
        else
        {
            Debug.Log("ImprovementUISetup: createUIOnStart is false, not creating UI automatically");
        }
    }

    [ContextMenu("Create Improvement UI")]
    public void CreateImprovementUI()
    {
        Debug.Log("Creating Improvement UI...");
        
        // Find or create Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
            Debug.Log("Created new Canvas");
        }


    // Create improvement panel (smaller, centered, lighter background)
    GameObject improvementPanel = new GameObject("ImprovementPanel");
    improvementPanel.transform.SetParent(canvas.transform, false);

    RectTransform panelRect = improvementPanel.AddComponent<RectTransform>();
    panelRect.sizeDelta = new Vector2(400, 300);
    panelRect.anchorMin = new Vector2(0.5f, 0.5f);
    panelRect.anchorMax = new Vector2(0.5f, 0.5f);
    panelRect.pivot = new Vector2(0.5f, 0.5f);
    panelRect.anchoredPosition = Vector2.zero;

    // Add lighter semi-transparent background
    Image panelImage = improvementPanel.AddComponent<Image>();
    panelImage.color = new Color(0, 0, 0, 0.4f);

    // Create content area with padding
    GameObject contentArea = new GameObject("ContentArea");
    contentArea.transform.SetParent(improvementPanel.transform, false);

    RectTransform contentRect = contentArea.AddComponent<RectTransform>();
    contentRect.anchorMin = new Vector2(0, 0);
    contentRect.anchorMax = new Vector2(1, 1);
    contentRect.offsetMin = new Vector2(20, 20);
    contentRect.offsetMax = new Vector2(-20, -20);

    Image contentImage = contentArea.AddComponent<Image>();
    contentImage.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);

    // Create title
    GameObject titleObj = new GameObject("Title");
    titleObj.transform.SetParent(contentArea.transform, false);

    RectTransform titleRect = titleObj.AddComponent<RectTransform>();
    titleRect.anchorMin = new Vector2(0, 0.85f);
    titleRect.anchorMax = new Vector2(1, 1);
    titleRect.offsetMin = Vector2.zero;
    titleRect.offsetMax = Vector2.zero;

    Text titleText = titleObj.AddComponent<Text>();
    titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    titleText.fontSize = 22;
    titleText.color = Color.white;
    titleText.alignment = TextAnchor.MiddleCenter;
    titleText.text = "Choose an Improvement";

    // Create button container
    GameObject buttonContainer = new GameObject("ButtonContainer");
    buttonContainer.transform.SetParent(contentArea.transform, false);

    RectTransform buttonContainerRect = buttonContainer.AddComponent<RectTransform>();
    buttonContainerRect.anchorMin = new Vector2(0.1f, 0.15f);
    buttonContainerRect.anchorMax = new Vector2(0.9f, 0.8f);
    buttonContainerRect.offsetMin = Vector2.zero;
    buttonContainerRect.offsetMax = Vector2.zero;

    // Add vertical layout group for buttons
    VerticalLayoutGroup layoutGroup = buttonContainer.AddComponent<VerticalLayoutGroup>();
    layoutGroup.spacing = 16;
    layoutGroup.padding = new RectOffset(10, 10, 10, 10);
    layoutGroup.childForceExpandWidth = true;
    layoutGroup.childForceExpandHeight = false;
    layoutGroup.childControlHeight = true;

    ContentSizeFitter sizeFitter = buttonContainer.AddComponent<ContentSizeFitter>();
    sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

    // Create close button
    GameObject closeButton = new GameObject("CloseButton");
    closeButton.transform.SetParent(contentArea.transform, false);

    RectTransform closeRect = closeButton.AddComponent<RectTransform>();
    closeRect.anchorMin = new Vector2(0.85f, 0.02f);
    closeRect.anchorMax = new Vector2(0.98f, 0.12f);
    closeRect.offsetMin = Vector2.zero;
    closeRect.offsetMax = Vector2.zero;

    Image closeImage = closeButton.AddComponent<Image>();
    closeImage.color = new Color(0.8f, 0.2f, 0.2f, 0.85f);

    Button closeButtonComponent = closeButton.AddComponent<Button>();
    closeButtonComponent.targetGraphic = closeImage;

    GameObject closeTextObj = new GameObject("Text");
    closeTextObj.transform.SetParent(closeButton.transform, false);

    RectTransform closeTextRect = closeTextObj.AddComponent<RectTransform>();
    closeTextRect.anchorMin = Vector2.zero;
    closeTextRect.anchorMax = Vector2.one;
    closeTextRect.offsetMin = Vector2.zero;
    closeTextRect.offsetMax = Vector2.zero;

    Text closeText = closeTextObj.AddComponent<Text>();
    closeText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    closeText.fontSize = 16;
    closeText.color = Color.white;
    closeText.alignment = TextAnchor.MiddleCenter;
    closeText.text = "X";

        // Add ImprovementSelectionUI component
        ImprovementSelectionUI improvementUI = improvementPanel.AddComponent<ImprovementSelectionUI>();
        
        // Use reflection to properly assign the private serialized fields
        var improvementUIType = typeof(ImprovementSelectionUI);
        
        var panelField = improvementUIType.GetField("improvementPanel", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (panelField != null)
            panelField.SetValue(improvementUI, improvementPanel);

        var containerField = improvementUIType.GetField("buttonContainer", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (containerField != null)
            containerField.SetValue(improvementUI, buttonContainer.transform);

        var closeField = improvementUIType.GetField("closeButton", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (closeField != null)
            closeField.SetValue(improvementUI, closeButtonComponent);

        Debug.Log("ImprovementSelectionUI component added and configured");
        Debug.Log("All UI references have been automatically assigned");
        
        // Verify the UI was created properly
        Debug.Log($"Created objects - Panel: {improvementPanel != null}, Container: {buttonContainer != null}, Close: {closeButtonComponent != null}");
        Debug.Log($"ImprovementSelectionUI component added: {improvementUI != null}");
        
        // Try to trigger it immediately for testing
        if (improvementUI != null)
        {
            Debug.Log("Testing UI immediately...");
            // Don't trigger automatically, just log that it's ready
            Debug.Log("UI is ready. Press 'I' to test or wait for level up.");
        }

        // Add ImprovementManager to scene if it doesn't exist
        ImprovementManager existingManager = FindObjectOfType<ImprovementManager>();
        if (existingManager == null)
        {
            GameObject managerObj = new GameObject("ImprovementManager");
            managerObj.AddComponent<ImprovementManager>();
            Debug.Log("ImprovementManager created");
        }
        else
        {
            Debug.Log("ImprovementManager already exists");
        }

        Debug.Log("Improvement UI created successfully!");
        Debug.Log("IMPORTANT: You need to manually assign the UI references in the ImprovementSelectionUI component in the Inspector!");
    }

    [ContextMenu("Test Improvement UI")]
    public void TestImprovementUI()
    {
        Debug.Log("ImprovementUISetup: Testing improvement UI...");
        ImprovementSelectionUI ui = FindObjectOfType<ImprovementSelectionUI>();
        if (ui != null)
        {
            Debug.Log("ImprovementUISetup: Found ImprovementSelectionUI, triggering selection");
            ui.TriggerImprovementSelection();
        }
        else
        {
            Debug.LogWarning("ImprovementUISetup: ImprovementSelectionUI not found. Create the UI first.");
            
            // List all ImprovementSelectionUI components in scene
            ImprovementSelectionUI[] allUIs = FindObjectsOfType<ImprovementSelectionUI>();
            Debug.Log($"ImprovementUISetup: Found {allUIs.Length} ImprovementSelectionUI components in scene");
        }
    }
    
    private void Update()
    {
        // Press 'I' key to test the improvement UI (using new Input System)
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            Debug.Log("ImprovementUISetup: 'I' key pressed!");
            TestImprovementUI();
        }
        
        // Press 'U' key to force create UI if it doesn't exist
        if (Keyboard.current != null && Keyboard.current.uKey.wasPressedThisFrame)
        {
            Debug.Log("ImprovementUISetup: 'U' key pressed - Force creating UI!");
            CreateImprovementUI();
        }
    }
}