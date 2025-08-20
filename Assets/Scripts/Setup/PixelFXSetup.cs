using UnityEngine;

public class PixelFXSetup : MonoBehaviour
{
    [Header("PixelFX Setup Helper")]
    [SerializeField] private bool showInstructions = true;
    
    void Start()
    {
        if (showInstructions)
        {
            Debug.Log("=== PIXELFX SETUP INSTRUCTIONS ===");
            Debug.Log("To use PixelFX fireball effects:");
            Debug.Log("1. Create a 'Resources' folder in Assets/ if it doesn't exist");
            Debug.Log("2. Copy the PixelFX_vol1/Pref folder into Assets/Resources/");
            Debug.Log("3. Or simply use the Fireball Type setting in PlayerShooter (1-5)");
            Debug.Log("4. The system will automatically find and use the effects!");
            Debug.Log("=====================================");
        }
        
        // Test if we can find the prefabs
        TestPixelFXAccess();
    }
    
    void TestPixelFXAccess()
    {
        Debug.Log("=== TESTING PIXELFX ACCESS ===");
        
        for (int i = 1; i <= 5; i++)
        {
            // Try different paths to find the prefabs
            string[] testPaths = {
                $"sidefire{i}",
                $"PixelFX_vol1/Pref/sidefire{i}",
                $"Pref/sidefire{i}"
            };
            
            bool found = false;
            foreach (string path in testPaths)
            {
                GameObject prefab = Resources.Load<GameObject>(path);
                if (prefab != null)
                {
                    Debug.Log($"✅ Found sidefire{i} at path: {path}");
                    found = true;
                    break;
                }
            }
            
            if (!found)
            {
                Debug.Log($"❌ Could not find sidefire{i} - will use simple fire effect");
            }
        }
        
        Debug.Log("===============================");
    }
    
    [ContextMenu("Copy PixelFX to Resources")]
    void CopyPixelFXToResources()
    {
        Debug.Log("To copy PixelFX to Resources folder:");
        Debug.Log("1. In Project window, create 'Resources' folder in Assets");
        Debug.Log("2. Copy 'PixelFX_vol1/Pref' folder into 'Assets/Resources/'");
        Debug.Log("3. Prefabs will be accessible via Resources.Load()");
    }
}