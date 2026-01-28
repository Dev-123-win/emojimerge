using UnityEngine;

public class QualityManager : MonoBehaviour
{
    public static QualityManager Instance;

    public int targetFrameRate = 60;
    public bool useLowQuality = false;

    void Awake()
    {
        Instance = this;
        
        // AUTO-DETECT DEVICE POWER
        // Heuristic: If System Memory < 3GB OR Graphics Memory < 1GB, treat as Low End
        bool isLowEnd = SystemInfo.systemMemorySize < 3000 || SystemInfo.graphicsMemorySize < 1000;
        
        // Also check refresh rate (some low end screens are locked)
        // Set initial state
        SetLowQuality(isLowEnd);
        
        Debug.Log($"Device Specs: RAM={SystemInfo.systemMemorySize}MB, VRAM={SystemInfo.graphicsMemorySize}MB. Setting LowQuality={isLowEnd}");
    }

    public void SetLowQuality(bool enable)
    {
        useLowQuality = enable;
        
        // High = Toon Shader (with wobble/specular), Low = Simple Toon
        Shader highShader = Shader.Find("Custom/ToonEmoji3D"); 
        Shader lowShader = Shader.Find("Custom/Emoji3DLite");
        Shader targetShader = enable ? lowShader : highShader;

        // Apply to the material globally (assuming all emojis use the same shared material)
        // Note: This requires the material to be accessible. A cleaner way would be to have referencing.
        // For now, we will find the emoji prefab material if possible, or use a static reference.
        
        Material emojiMat = Resources.Load<Material>("Emoji3D_Mat"); // Requires material in Resources, OR we find it in scene
        // Better approach: Find one active emoji and swap its shared material shader
        Renderer r = FindObjectOfType<Renderer>();
        if (r != null && r.sharedMaterial != null && r.sharedMaterial.name.Contains("Emoji"))
        {
            r.sharedMaterial.shader = targetShader;
        }

        if (enable)
        {
            Application.targetFrameRate = 30;
            Time.fixedDeltaTime = 0.033f;
            QualitySettings.vSyncCount = 0;
            Debug.Log("Switched to Low Quality (Lite Shader + 30 FPS)");
        }
        else
        {
            Application.targetFrameRate = 60;
            Time.fixedDeltaTime = 0.02f;
            Debug.Log("Switched to High Quality (Full Shader + 60 FPS)");
        }
    }
}
