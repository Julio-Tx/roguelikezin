using UnityEngine;

public class SimpleImprovementTrigger : MonoBehaviour
{
    [Header("Test Improvement System")]
    [SerializeField] private KeyCode testKey = KeyCode.I;
    
    private ImprovementSelectionUI improvementUI;
    
    private void Start()
    {
        // This simple script just tests the improvement system
        improvementUI = FindObjectOfType<ImprovementSelectionUI>();
        
        if (improvementUI == null)
        {
            Debug.LogWarning("No ImprovementSelectionUI found in scene. Please create the UI first.");
        }
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            TestImprovement();
        }
    }
    
    public void TestImprovement()
    {
        if (improvementUI != null)
        {
            improvementUI.TriggerImprovementSelection();
            Debug.Log($"Triggered improvement selection with {testKey} key");
        }
        else
        {
            Debug.LogWarning("ImprovementSelectionUI not found!");
        }
    }
}