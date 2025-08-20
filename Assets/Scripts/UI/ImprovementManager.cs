using UnityEngine;
using System.Collections.Generic;

public class ImprovementManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerShooterClean playerShooter;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerLevel playerLevel;

    private Dictionary<ImprovementType, float> improvementValues = new Dictionary<ImprovementType, float>();
    private ImprovementSelectionUI improvementUI;

    private void Start()
    {
        Debug.Log("ImprovementManager: Starting...");
        
        // Find components if not assigned
        if (playerShooter == null)
            playerShooter = FindObjectOfType<PlayerShooterClean>();
        
        if (playerController == null)
            playerController = FindObjectOfType<PlayerController>();
            
        if (playerLevel == null)
            playerLevel = FindObjectOfType<PlayerLevel>();

        improvementUI = FindObjectOfType<ImprovementSelectionUI>();

        Debug.Log($"ImprovementManager: Found playerLevel? {playerLevel != null}");
        Debug.Log($"ImprovementManager: Found improvementUI? {improvementUI != null}");

        // Subscribe to level up events
        if (playerLevel != null)
        {
            playerLevel.OnLevelUp.AddListener(OnPlayerLevelUp);
            Debug.Log("ImprovementManager: Subscribed to OnLevelUp event");
        }
        else
        {
            Debug.LogWarning("ImprovementManager: PlayerLevel not found! Cannot listen for level up events.");
        }

        // Initialize improvement values
        InitializeImprovements();
    }

    private void InitializeImprovements()
    {
        // Set base values for all improvement types
        foreach (ImprovementType type in System.Enum.GetValues(typeof(ImprovementType)))
        {
            improvementValues[type] = 0f;
        }
    }

    private void OnPlayerLevelUp(int newLevel)
    {
        Debug.Log($"Player leveled up to level {newLevel}! Showing improvement selection...");
        
        if (improvementUI != null)
        {
            improvementUI.TriggerImprovementSelection();
        }
        else
        {
            Debug.LogWarning("ImprovementSelectionUI not found!");
        }
    }

    public void ApplyImprovement(PlayerImprovement improvement)
    {
        if (!improvement.CanUpgrade())
        {
            Debug.LogWarning($"Cannot upgrade {improvement.name} - already at max level");
            return;
        }

        // Increase the improvement level
        improvement.currentLevel++;
        
        // Add the improvement value to our tracking
        if (!improvementValues.ContainsKey(improvement.type))
        {
            improvementValues[improvement.type] = 0f;
        }
        improvementValues[improvement.type] += improvement.value;

        // Apply the improvement effect
        ApplyImprovementEffect(improvement.type, improvement.value);

        Debug.Log($"Applied improvement: {improvement.name} (Level {improvement.currentLevel})");
    }

    private void ApplyImprovementEffect(ImprovementType type, float value)
    {
        switch (type)
        {
            case ImprovementType.FireRate:
                ApplyFireRateImprovement(value);
                break;
            
            case ImprovementType.BulletSpeed:
                ApplyBulletSpeedImprovement(value);
                break;
            
            case ImprovementType.Damage:
                ApplyDamageImprovement(value);
                break;
            
            case ImprovementType.Range:
                ApplyRangeImprovement(value);
                break;
            
            case ImprovementType.MovementSpeed:
                ApplyMovementSpeedImprovement(value);
                break;
            
            case ImprovementType.MaxHealth:
                ApplyMaxHealthImprovement(value);
                break;
            
            case ImprovementType.MultiShot:
                ApplyMultiShotImprovement(value);
                break;
            
            default:
                Debug.Log($"Improvement type {type} not yet implemented");
                break;
        }
    }

    private void ApplyFireRateImprovement(float value)
    {
        if (playerShooter != null)
        {
            // Decrease shoot interval to increase fire rate
            float currentInterval = GetPrivateField<float>(playerShooter, "shootInterval");
            float newInterval = currentInterval * (1f - value);
            SetPrivateField(playerShooter, "shootInterval", newInterval);
            
            Debug.Log($"Fire rate improved! Shoot interval: {currentInterval:F2} -> {newInterval:F2}");
        }
    }

    private void ApplyBulletSpeedImprovement(float value)
    {
        if (playerShooter != null)
        {
            float currentSpeed = GetPrivateField<float>(playerShooter, "bulletSpeed");
            float newSpeed = currentSpeed * (1f + value);
            SetPrivateField(playerShooter, "bulletSpeed", newSpeed);
            
            Debug.Log($"Bullet speed improved! Speed: {currentSpeed:F2} -> {newSpeed:F2}");
        }
    }

    private void ApplyDamageImprovement(float value)
    {
        // This would require modifying the Bullet class to have configurable damage
        Debug.Log($"Damage improvement applied: +{value * 100}%");
        // TODO: Implement damage scaling in Bullet.cs
    }

    private void ApplyRangeImprovement(float value)
    {
        // This would require modifying the shooting range detection
        Debug.Log($"Range improvement applied: +{value * 100}%");
        // TODO: Implement range scaling in PlayerShooterClean.cs
    }

    private void ApplyMovementSpeedImprovement(float value)
    {
        if (playerController != null)
        {
            // Try to access movement speed field
            try
            {
                float currentSpeed = GetPrivateField<float>(playerController, "speed");
                float newSpeed = currentSpeed * (1f + value);
                SetPrivateField(playerController, "speed", newSpeed);
                
                Debug.Log($"Movement speed improved! Speed: {currentSpeed:F2} -> {newSpeed:F2}");
            }
            catch
            {
                Debug.LogWarning("Could not access player movement speed field");
            }
        }
    }

    private void ApplyMaxHealthImprovement(float value)
    {
        // This would require a health system
        Debug.Log($"Max health improvement applied: +{value * 100}%");
        // TODO: Implement health system
    }

    private void ApplyMultiShotImprovement(float value)
    {
        // This would require modifying shooting to fire multiple bullets
        Debug.Log($"Multi-shot improvement applied: +{value} additional bullets");
        // TODO: Implement multi-shot in PlayerShooterClean.cs
    }

    // Helper methods for accessing private fields using reflection
    private T GetPrivateField<T>(object obj, string fieldName)
    {
        var field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            return (T)field.GetValue(obj);
        }
        
        throw new System.Exception($"Field {fieldName} not found");
    }

    private void SetPrivateField(object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            field.SetValue(obj, value);
        }
        else
        {
            Debug.LogWarning($"Field {fieldName} not found");
        }
    }

    // Public method to get current improvement value
    public float GetImprovementValue(ImprovementType type)
    {
        return improvementValues.ContainsKey(type) ? improvementValues[type] : 0f;
    }
}