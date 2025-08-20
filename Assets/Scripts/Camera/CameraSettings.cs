using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraSettings : MonoBehaviour
{
    void Start()
    {
        // Get the camera
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            // Set clear flags to solid color
            cam.clearFlags = CameraClearFlags.SolidColor;
            // Set background color
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.08f);
        }

        // Try to find the Universal Camera Data
        var camData = GetComponent<UniversalAdditionalCameraData>();
        if (camData != null)
        {
            // Set the background color in URP
            camData.renderType = CameraRenderType.Base;
        }
    }
}