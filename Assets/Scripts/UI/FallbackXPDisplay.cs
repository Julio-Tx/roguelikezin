using UnityEngine;

public class FallbackXPDisplay : MonoBehaviour
{
    private PlayerLevel playerLevel;
    private string displayText = "Level 1 - 0/5 XP";
    
    void Start()
    {
        Debug.Log("FallbackXPDisplay: Starting fallback UI...");
        FindPlayerLevel();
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
                UpdateDisplay(playerLevel.CurrentXP, playerLevel.RequiredXP, playerLevel.CurrentLevel);
                Debug.Log("FallbackXPDisplay: Connected to PlayerLevel");
            }
            else
            {
                Debug.LogError("FallbackXPDisplay: PlayerLevel not found!");
            }
        }
        else
        {
            Debug.LogError("FallbackXPDisplay: Player not found!");
        }
    }
    
    void UpdateDisplay(int currentXP, int requiredXP, int level)
    {
        displayText = $"Level {level} - {currentXP}/{requiredXP} XP";
        Debug.Log($"FallbackXPDisplay: Updated to '{displayText}'");
    }
    
    void OnGUI()
    {
        // OnGUI always works - this will definitely show up
        GUIStyle style = new GUIStyle();
        style.fontSize = 32; // Reduced from 60 to 32 - more reasonable size
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.yellow;
        style.alignment = TextAnchor.MiddleCenter; // Center the text alignment
        
        // Calculate proper center position
        float textWidth = 400f; // Width for the text area
        float textHeight = 60f;
        float x = (Screen.width - textWidth) / 2f; // Properly center horizontally
        float y = 30f;
        
        // Black outline effect
        GUI.color = Color.black;
        GUI.Label(new Rect(x + 1, y + 1, textWidth, textHeight), displayText, style);
        GUI.Label(new Rect(x - 1, y + 1, textWidth, textHeight), displayText, style);
        GUI.Label(new Rect(x + 1, y - 1, textWidth, textHeight), displayText, style);
        GUI.Label(new Rect(x - 1, y - 1, textWidth, textHeight), displayText, style);
        
        // Main text
        GUI.color = Color.yellow;
        GUI.Label(new Rect(x, y, textWidth, textHeight), displayText, style);
        
        GUI.color = Color.white; // Reset color
    }
    
    void OnDestroy()
    {
        if (playerLevel != null)
        {
            playerLevel.OnXPChanged.RemoveListener(UpdateDisplay);
        }
    }
}