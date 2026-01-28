using UnityEngine;

public class EmojiVisuals : MonoBehaviour
{
    public Renderer meshRenderer;
    private Material mat;
    
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");
    private static readonly int DissolveAmount = Shader.PropertyToID("_DissolveAmount");
    private static readonly int MergeGlow = Shader.PropertyToID("_MergeGlow");

    [Header("Manual Adjustment")]
    [Tooltip("Adjust this if the emoji face is sideways. Usually (0, -90, 0) or (0, 0, 0)")]
    public Vector3 rotationOffset = new Vector3(0, -90, 0);

    void Awake()
    {
        CacheComponents();
        ApplyRotation();
    }

    private void CacheComponents()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponentInChildren<Renderer>();
            
        if (meshRenderer != null)
            mat = meshRenderer.material;
    }

    private void ApplyRotation()
    {
        // Apply the rotation offset to ensure the face looks at the camera
        transform.localRotation = Quaternion.Euler(rotationOffset);
    }

    public void InitializeVisuals(Texture2D emojiTexture)
    {
        CacheComponents();
        ApplyRotation();

        if (mat != null)
        {
            // RESET SHADER: Crucial for pooled objects that were previously merging
            if (mat.shader.name != "Custom/ToonEmoji3D")
            {
                Shader toonShader = Shader.Find("Custom/ToonEmoji3D");
                if (toonShader != null) mat.shader = toonShader;
            }

            // Reset merge-specific properties
            mat.SetFloat("_SwirlAmount", 0f);
            mat.SetFloat("_ImplodeAmount", 0f);
            mat.SetFloat("_MergeGlow", 0f);
            mat.SetFloat("_FlashAmount", 0f);

            if (emojiTexture != null)
            {
                mat.SetTexture(MainTex, emojiTexture);
            }
        }
    }

    public void PlayFlash(float duration = 0.2f)
    {
        if (mat == null) return;
        LeanTween.value(gameObject, 0, 1, duration * 0.5f)
            .setLoopPingPong(1)
            .setOnUpdate((float val) => {
                if (mat != null) mat.SetFloat(FlashAmount, val);
            });
    }

    public void PlayMergeGlow(float duration = 0.5f)
    {
        if (mat == null) return;
        
        // Glow up and down
        LeanTween.value(gameObject, 0, 2, duration * 0.4f)
            .setEaseOutQuad()
            .setOnUpdate((float val) => {
                if (mat != null) mat.SetFloat(MergeGlow, val);
            })
            .setOnComplete(() => {
                LeanTween.value(gameObject, 2, 0, duration * 0.6f)
                    .setEaseInQuad()
                    .setOnUpdate((float val) => {
                        if (mat != null) mat.SetFloat(MergeGlow, val);
                    });
            });
            
        // Shine/Scale effect
        LeanTween.scale(gameObject, transform.localScale * 1.3f, 0.15f).setEaseOutQuad().setLoopPingPong(1);
    }

    public void PlayDissolve(float duration = 0.5f, System.Action onComplete = null)
    {
        if (mat == null) { onComplete?.Invoke(); return; }
        LeanTween.value(gameObject, 0, 1, duration)
            .setOnUpdate((float val) => {
                if (mat != null) mat.SetFloat(DissolveAmount, val);
            })
            .setOnComplete(() => onComplete?.Invoke());
    }

    public void PlayBounce()
    {
        LeanTween.cancel(gameObject);
        
        // Use the parent emoji for base scale reference if possible
        Emoji parentEmoji = GetComponentInParent<Emoji>();
        float baseScale = parentEmoji != null ? parentEmoji.data.scale : transform.localScale.x;
        
        transform.localScale = Vector3.one * baseScale;
        
        LeanTween.scale(gameObject, Vector3.one * baseScale * 1.2f, 0.1f).setEaseOutQuad().setLoopPingPong(1);
        LeanTween.rotateAround(gameObject, Vector3.up, 360f, 0.5f).setEaseOutBack();
    }
}
