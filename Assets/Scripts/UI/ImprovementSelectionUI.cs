using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class ImprovementSelectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject improvementPanel;
    [SerializeField] private GameObject improvementButtonPrefab;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button closeButton;

    [Header("Settings")]
    [SerializeField] private int improvementsToShow = 3;

    private List<PlayerImprovement> availableImprovements;
    private List<GameObject> currentButtons = new List<GameObject>();
    private ImprovementManager improvementManager;

    private void Start()
    {
        improvementManager = FindObjectOfType<ImprovementManager>();
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ClosePanel);
        }

        // Hide panel initially
        if (improvementPanel != null)
        {
            improvementPanel.SetActive(false);
        }

        InitializeAvailableImprovements();
    }

    private void InitializeAvailableImprovements()
    {
        availableImprovements = new List<PlayerImprovement>
        {
            new PlayerImprovement("Rapid Fire", "Increase shooting speed by 20%", ImprovementType.FireRate, 0.2f),
            new PlayerImprovement("Bullet Velocity", "Increase bullet speed by 25%", ImprovementType.BulletSpeed, 0.25f),
            new PlayerImprovement("Enhanced Damage", "Increase bullet damage by 30%", ImprovementType.Damage, 0.3f),
            new PlayerImprovement("Extended Range", "Increase shooting range by 40%", ImprovementType.Range, 0.4f),
            new PlayerImprovement("Multi-Shot", "Fire additional bullets", ImprovementType.MultiShot, 1f),
            new PlayerImprovement("Piercing Shots", "Bullets go through enemies", ImprovementType.PiercingShots, 1f),
            new PlayerImprovement("Swift Movement", "Increase movement speed by 20%", ImprovementType.MovementSpeed, 0.2f),
            new PlayerImprovement("Health Boost", "Increase maximum health by 25%", ImprovementType.MaxHealth, 0.25f)
        };
    }

    public void ShowImprovementSelection()
    {
        Debug.Log("ImprovementSelectionUI: ShowImprovementSelection called");
        Debug.Log($"ImprovementSelectionUI: improvementPanel is null? {improvementPanel == null}");
        Debug.Log($"ImprovementSelectionUI: buttonContainer is null? {buttonContainer == null}");
        
        // Clear existing buttons
        ClearCurrentButtons();

        // Get random improvements that can still be upgraded
        List<PlayerImprovement> selectableImprovements = availableImprovements
            .Where(imp => imp.CanUpgrade())
            .OrderBy(x => Random.value)
            .Take(improvementsToShow)
            .ToList();

        Debug.Log($"ImprovementSelectionUI: Found {selectableImprovements.Count} selectable improvements");

        // Create buttons for each improvement
        foreach (PlayerImprovement improvement in selectableImprovements)
        {
            CreateImprovementButton(improvement);
        }

        // Show the panel
        if (improvementPanel != null)
        {
            improvementPanel.SetActive(true);
            Time.timeScale = 0f; // Pause the game
            Debug.Log("ImprovementSelectionUI: Panel activated and game paused");
        }
        else
        {
            Debug.LogError("ImprovementSelectionUI: improvementPanel is null! Cannot show UI.");
        }
    }

    private void CreateImprovementButton(PlayerImprovement improvement)
    {
        GameObject buttonObj;
        
        if (improvementButtonPrefab != null)
        {
            // Use prefab if available
            buttonObj = Instantiate(improvementButtonPrefab, buttonContainer);
        }
        else
        {
            // Create button programmatically
            buttonObj = CreateImprovementButtonProgrammatically();
        }

        // Set up button text and functionality
        SetupImprovementButton(buttonObj, improvement);
        currentButtons.Add(buttonObj);
    }

    private GameObject CreateImprovementButtonProgrammatically()
    {
        // Create button GameObject
        GameObject buttonObj = new GameObject("ImprovementButton");
        buttonObj.transform.SetParent(buttonContainer, false);

        // Add RectTransform
        RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(250, 80);

        // Add Image component for background
        Image backgroundImage = buttonObj.AddComponent<Image>();
        backgroundImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        // Add Button component
        Button button = buttonObj.AddComponent<Button>();
        
        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 10);
        textRect.offsetMax = new Vector2(-10, -10);

        Text text = textObj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.text = "Improvement";

        // Set button target graphic
        button.targetGraphic = backgroundImage;

        return buttonObj;
    }

    private void SetupImprovementButton(GameObject buttonObj, PlayerImprovement improvement)
    {
        Button button = buttonObj.GetComponent<Button>();
        Text text = buttonObj.GetComponentInChildren<Text>();

        if (text != null)
        {
            text.text = improvement.GetDisplayText();
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectImprovement(improvement));
        }
    }

    private void SelectImprovement(PlayerImprovement improvement)
    {
        Debug.Log($"Selected improvement: {improvement.name}");
        
        if (improvementManager != null)
        {
            improvementManager.ApplyImprovement(improvement);
        }

        ClosePanel();
    }

    private void ClosePanel()
    {
        if (improvementPanel != null)
        {
            improvementPanel.SetActive(false);
            Time.timeScale = 1f; // Resume the game
        }

        ClearCurrentButtons();
    }

    private void ClearCurrentButtons()
    {
        foreach (GameObject button in currentButtons)
        {
            if (button != null)
            {
                Destroy(button);
            }
        }
        currentButtons.Clear();
    }

    // Public method to trigger improvement selection (call this when player levels up)
    public void TriggerImprovementSelection()
    {
        Debug.Log("ImprovementSelectionUI: TriggerImprovementSelection called");
        ShowImprovementSelection();
    }
}