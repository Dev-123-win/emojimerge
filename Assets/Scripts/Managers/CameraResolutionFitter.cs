using UnityEngine;

public class CameraResolutionFitter : MonoBehaviour
{
    [Header("Settings")]
    public float targetWidth = 9.0f; // The width of your container/game board in meters
    
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        AdjustCamera();
    }

    void AdjustCamera()
    {
        if (cam == null) return;

        // Current screen aspect ratio (Width / Height)
        float currentAspect = (float)Screen.width / Screen.height;
        
        // Orthographic size is half of the vertical height.
        // We calculate height based on our target world width.
        float requiredSize = (targetWidth / currentAspect) / 2f;
        
        cam.orthographicSize = requiredSize;
    }

    // Call this if the screen changes (like testing in editor)
    #if UNITY_EDITOR
    void Update()
    {
        AdjustCamera();
    }
    #endif
}
