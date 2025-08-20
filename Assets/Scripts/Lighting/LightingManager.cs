using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightingManager : MonoBehaviour
{
    [Header("Global Light Settings")]
    [SerializeField] private Color globalLightColor = Color.white;
    [SerializeField] private float globalLightIntensity = 1f;

    [Header("Player Light Settings")]
    [SerializeField] private bool addPlayerLight = true;
    [SerializeField] private Color playerLightColor = new Color(1f, 0.9f, 0.7f, 1f); // Warm light
    [SerializeField] private float playerLightIntensity = 1.5f;
    [SerializeField] private float playerLightRadius = 8f;

    private GameObject globalLight;
    private GameObject playerLight;
    private Transform playerTransform;

    void Start()
    {
        // Find the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        CreateGlobalLight();
        
        if (addPlayerLight && playerTransform != null)
        {
            CreatePlayerLight();
        }
    }

    void Update()
    {
        // Follow player with the light
        if (playerLight != null && playerTransform != null)
        {
            playerLight.transform.position = playerTransform.position;
        }
    }

    private void CreateGlobalLight()
    {
        // Create global directional light
        globalLight = new GameObject("Global Light");
        globalLight.transform.parent = transform;
        
        Light lightComponent = globalLight.AddComponent<Light>();
        lightComponent.type = LightType.Directional;
        lightComponent.color = globalLightColor;
        lightComponent.intensity = globalLightIntensity;
        lightComponent.shadows = LightShadows.None; // No shadows for 2D
        
        // Rotate to shine down
        globalLight.transform.rotation = Quaternion.Euler(90, 0, 0);
        
        Debug.Log("Global light created successfully!");
    }

    private void CreatePlayerLight()
    {
        // Create player point light
        playerLight = new GameObject("Player Light");
        
        Light lightComponent = playerLight.AddComponent<Light>();
        lightComponent.type = LightType.Point;
        lightComponent.color = playerLightColor;
        lightComponent.intensity = playerLightIntensity;
        lightComponent.range = playerLightRadius;
        lightComponent.shadows = LightShadows.None; // No shadows for 2D
        
        // Position at player
        if (playerTransform != null)
        {
            playerLight.transform.position = playerTransform.position;
        }
        
        Debug.Log("Player light created successfully!");
    }

    // Public methods to adjust lighting at runtime
    public void SetGlobalLightIntensity(float intensity)
    {
        if (globalLight != null)
        {
            globalLight.GetComponent<Light>().intensity = intensity;
        }
    }

    public void SetPlayerLightIntensity(float intensity)
    {
        if (playerLight != null)
        {
            playerLight.GetComponent<Light>().intensity = intensity;
        }
    }

    public void SetPlayerLightColor(Color color)
    {
        if (playerLight != null)
        {
            playerLight.GetComponent<Light>().color = color;
        }
    }
}