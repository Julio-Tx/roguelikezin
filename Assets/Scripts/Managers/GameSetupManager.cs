using UnityEngine;

public class GameSetupManager : MonoBehaviour
{
    [Header("Auto-Setup Options")]
    [SerializeField] private bool autoCreatePlayerUI = false; // Disable original UI
    [SerializeField] private bool ensurePlayerHasComponents = true;
    [SerializeField] private bool createSimpleXPDisplay = false; // Disabled
    [SerializeField] private bool createLargeXPDisplay = false; // Disabled
    [SerializeField] private bool createFallbackXPDisplay = true; // New fallback display
    
    private void Awake()
    {
        if (autoCreatePlayerUI)
        {
            SetupPlayerUI();
        }
        
        if (ensurePlayerHasComponents)
        {
            SetupPlayerComponents();
        }
        
        if (createSimpleXPDisplay)
        {
            SetupSimpleXPDisplay();
        }
        
        if (createLargeXPDisplay)
        {
            SetupLargeXPDisplay();
        }
        
        if (createFallbackXPDisplay)
        {
            SetupFallbackXPDisplay();
        }
    }
    
    private void SetupPlayerUI()
    {
        // Check if PlayerUI already exists
        PlayerUI existingUI = FindObjectOfType<PlayerUI>();
        if (existingUI == null)
        {
            // Create a new GameObject for PlayerUI
            GameObject uiManager = new GameObject("UI Manager");
            uiManager.AddComponent<PlayerUI>();
            Debug.Log("GameSetupManager: Created PlayerUI component on new UI Manager GameObject");
        }
        else
        {
            Debug.Log("GameSetupManager: PlayerUI already exists on: " + existingUI.gameObject.name);
        }
    }
    
    private void SetupPlayerComponents()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Ensure PlayerLevel component exists
            PlayerLevel playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel == null)
            {
                player.AddComponent<PlayerLevel>();
                Debug.Log("GameSetupManager: Added PlayerLevel component to Player");
            }
            
            Debug.Log("GameSetupManager: Player setup complete");
        }
        else
        {
            Debug.LogWarning("GameSetupManager: No Player GameObject found with 'Player' tag. Please make sure your player has the correct tag.");
        }
    }
    
    private void SetupSimpleXPDisplay()
    {
        // Check if SimpleXPDisplay already exists
        SimpleXPDisplay existingDisplay = FindObjectOfType<SimpleXPDisplay>();
        if (existingDisplay == null)
        {
            // Create a new GameObject for SimpleXPDisplay
            GameObject simpleDisplay = new GameObject("Simple XP Display Manager");
            simpleDisplay.AddComponent<SimpleXPDisplay>();
            Debug.Log("GameSetupManager: Created SimpleXPDisplay component for backup UI");
        }
        else
        {
            Debug.Log("GameSetupManager: SimpleXPDisplay already exists");
        }
    }
    
    private void SetupLargeXPDisplay()
    {
        // Check if LargeXPDisplay already exists
        LargeXPDisplay existingLargeDisplay = FindObjectOfType<LargeXPDisplay>();
        if (existingLargeDisplay == null)
        {
            // Create a new GameObject for LargeXPDisplay
            GameObject largeDisplay = new GameObject("Large XP Display Manager");
            largeDisplay.AddComponent<LargeXPDisplay>();
            Debug.Log("GameSetupManager: Created LargeXPDisplay component for MASSIVE UI");
        }
        else
        {
            Debug.Log("GameSetupManager: LargeXPDisplay already exists");
        }
    }
    
    private void SetupFallbackXPDisplay()
    {
        // Check if FallbackXPDisplay already exists
        FallbackXPDisplay existingFallback = FindObjectOfType<FallbackXPDisplay>();
        if (existingFallback == null)
        {
            // Create a new GameObject for FallbackXPDisplay
            GameObject fallbackDisplay = new GameObject("Fallback XP Display Manager");
            fallbackDisplay.AddComponent<FallbackXPDisplay>();
            Debug.Log("GameSetupManager: Created FallbackXPDisplay component - this will definitely show up!");
        }
        else
        {
            Debug.Log("GameSetupManager: FallbackXPDisplay already exists");
        }
    }
}