using UnityEngine;
using UnityEngine.Events;

public class PlayerLevel : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int baseXPRequired = 5; // XP needed for level 2

    [Header("Events")]
    public UnityEvent<int> OnLevelUp; // Event when player levels up
    public UnityEvent<int, int, int> OnXPChanged; // Event when XP changes (currentXP, requiredXP, level)

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;
    public int RequiredXP => GetRequiredXPForNextLevel();

    private void Start()
    {
        // Initialize UI
        OnXPChanged?.Invoke(currentXP, RequiredXP, currentLevel);
    }

    public void AddXP(int xpAmount)
    {
        currentXP += xpAmount;
        Debug.Log($"Gained {xpAmount} XP! Total: {currentXP}/{RequiredXP}");

        // Check for level up
        while (currentXP >= GetRequiredXPForNextLevel())
        {
            LevelUp();
        }

        // Update UI
        OnXPChanged?.Invoke(currentXP, RequiredXP, currentLevel);
    }

    private void LevelUp()
    {
        int xpForThisLevel = GetRequiredXPForNextLevel();
        currentXP -= xpForThisLevel; // Carry over excess XP
        currentLevel++;

        Debug.Log($"LEVEL UP! Now level {currentLevel}");
        
        // Trigger level up event
        OnLevelUp?.Invoke(currentLevel);
    }

    private int GetRequiredXPForNextLevel()
    {
        // Exponential formula: each level requires double the XP of the previous level
        // Level 1->2: 5 XP
        // Level 2->3: 10 XP  
        // Level 3->4: 20 XP
        // Level 4->5: 40 XP
        // etc.
        
        if (currentLevel == 1)
        {
            return baseXPRequired; // 5 XP for level 2
        }
        else
        {
            // For levels 3+: previous level requirement * 2
            return GetPreviousLevelRequirement() * 2;
        }
    }

    private int GetPreviousLevelRequirement()
    {
        // Calculate what the previous level required
        if (currentLevel <= 2)
        {
            return baseXPRequired; // Level 2 required 5 XP
        }
        else
        {
            // Recursive calculation for exponential growth
            int requirement = baseXPRequired;
            for (int level = 2; level < currentLevel; level++)
            {
                requirement *= 2;
            }
            return requirement;
        }
    }

    // Public methods for UI or other systems
    public float GetXPProgress()
    {
        return (float)currentXP / RequiredXP;
    }

    public string GetLevelText()
    {
        return $"Level {currentLevel}";
    }

    public string GetXPText()
    {
        return $"{currentXP}/{RequiredXP} XP";
    }
}