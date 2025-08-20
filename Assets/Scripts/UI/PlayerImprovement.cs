using UnityEngine;

[System.Serializable]
public class PlayerImprovement
{
    public string name;
    public string description;
    public Sprite icon;
    public ImprovementType type;
    public float value;
    public int maxLevel;
    public int currentLevel;

    public PlayerImprovement(string name, string description, ImprovementType type, float value, int maxLevel = 5)
    {
        this.name = name;
        this.description = description;
        this.type = type;
        this.value = value;
        this.maxLevel = maxLevel;
        this.currentLevel = 0;
    }

    public bool CanUpgrade()
    {
        return currentLevel < maxLevel;
    }

    public string GetDisplayText()
    {
        return $"{name} (Level {currentLevel}/{maxLevel})\n{description}";
    }
}

public enum ImprovementType
{
    FireRate,           // Increase shooting speed
    BulletSpeed,        // Increase bullet velocity
    Damage,             // Increase bullet damage
    Range,              // Increase shooting range
    MultiShot,          // Add additional bullets
    PiercingShots,      // Bullets go through enemies
    ExplosiveShots,     // Bullets explode on impact
    MovementSpeed,      // Increase player movement speed
    HealthRegeneration, // Regenerate health over time
    MaxHealth           // Increase maximum health
}