using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UIDebugger : MonoBehaviour
{
    [Header("Debug Options")]
    [SerializeField] private bool enableDebugLogs = true;
    [SerializeField] private bool createTestXP = true;
    
    private Keyboard keyboard;
    
    private void Start()
    {
        keyboard = Keyboard.current;
        
        if (enableDebugLogs)
        {
            DebugUISetup();
        }
    }
    
    private void Update()
    {
        // Press 'X' to add test XP (using new Input System)
        if (createTestXP && keyboard != null && keyboard.xKey.wasPressedThisFrame)
        {
            AddTestXP();
        }
    }
    
    private void DebugUISetup()
    {
        Debug.Log("=== UI DEBUG REPORT ===");
        
        // Check for Player GameObject
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("❌ No GameObject with 'Player' tag found!");
            Debug.LogError("FIX: Make sure your player GameObject has the 'Player' tag assigned.");
        }
        else
        {
            Debug.Log("✅ Player GameObject found: " + player.name);
            
            // Check for PlayerLevel component
            PlayerLevel playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel == null)
            {
                Debug.LogError("❌ PlayerLevel component not found on Player!");
                Debug.LogError("FIX: Add the PlayerLevel script to your Player GameObject.");
            }
            else
            {
                Debug.Log("✅ PlayerLevel component found");
                Debug.Log($"Current Level: {playerLevel.CurrentLevel}, XP: {playerLevel.CurrentXP}/{playerLevel.RequiredXP}");
            }
        }
        
        // Check for PlayerUI component
        PlayerUI playerUI = FindObjectOfType<PlayerUI>();
        if (playerUI == null)
        {
            Debug.LogError("❌ PlayerUI component not found in scene!");
            Debug.LogError("FIX: Add the PlayerUI script to a GameObject in your scene (preferably an empty GameObject named 'UI Manager').");
        }
        else
        {
            Debug.Log("✅ PlayerUI component found on: " + playerUI.gameObject.name);
        }
        
        // Check for Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("⚠️ No Canvas found in scene. PlayerUI will create one automatically.");
        }
        else
        {
            Debug.Log("✅ Canvas found: " + canvas.gameObject.name);
            Debug.Log($"Canvas render mode: {canvas.renderMode}");
            Debug.Log($"Canvas sorting order: {canvas.sortingOrder}");
        }
        
        // Check for UI elements
        Text[] allTexts = FindObjectsOfType<Text>();
        Slider[] allSliders = FindObjectsOfType<Slider>();
        
        Debug.Log($"Found {allTexts.Length} Text components in scene");
        Debug.Log($"Found {allSliders.Length} Slider components in scene");
        
        foreach (Text text in allTexts)
        {
            if (text.gameObject.name.Contains("Level") || text.gameObject.name.Contains("XP"))
            {
                Debug.Log($"UI Text found: {text.gameObject.name} - '{text.text}' - Active: {text.gameObject.activeInHierarchy}");
            }
        }
        
        foreach (Slider slider in allSliders)
        {
            if (slider.gameObject.name.Contains("XP"))
            {
                Debug.Log($"XP Slider found: {slider.gameObject.name} - Value: {slider.value} - Active: {slider.gameObject.activeInHierarchy}");
            }
        }
        
        Debug.Log("=== END DEBUG REPORT ===");
    }
    
    private void AddTestXP()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerLevel playerLevel = player.GetComponent<PlayerLevel>();
            if (playerLevel != null)
            {
                playerLevel.AddXP(1);
                Debug.Log("Added 1 test XP! Press 'X' again to add more.");
            }
            else
            {
                Debug.LogError("Cannot add XP: PlayerLevel component not found!");
            }
        }
        else
        {
            Debug.LogError("Cannot add XP: Player GameObject not found!");
        }
    }
}