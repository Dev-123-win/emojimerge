using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeManager : MonoBehaviour
{
    public Sprite rippleSprite; // Assign a white circle sprite in inspector
    public static MergeManager Instance;

    public List<EmojiData> evolutionChain;
    public GameObject emojiPrefab;

    // Combo System
    private int currentCombo = 0;
    private float comboTimer = 0f;
    private const float COMBO_WINDOW = 1.5f;

    [Header("Shaders")]
    public Shader mergeShader; // Assign 'Custom/SwirlMerge' in inspector

    private Queue<GameObject> ripplePool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        // Combo timer decay
        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                currentCombo = 0;
                UIManager.Instance?.HideCombo();
            }
        }
    }

    public void MergeEmojis(Emoji e1, Emoji e2)
    {
        // DOUBLE PROTECTION: Ensure neither is already merging
        if (e1.isMerged || e2.isMerged) return;

        e1.isMerged = true;
        e2.isMerged = true;

        Vector3 spawnPos = (e1.transform.position + e2.transform.position) / 2f;
        int nextLevel = e1.data.level + 1;

        // Ensure we don't go out of bounds
        if (nextLevel >= evolutionChain.Count) 
        {
            // Max level reached
            ReturnToPool(e1.gameObject);
            ReturnToPool(e2.gameObject);
            return;
        }

        // COMBO SYSTEM
        currentCombo++;
        comboTimer = COMBO_WINDOW;
        
        int baseScore = e1.data.scoreValue * 2;
        int comboBonus = currentCombo > 1 ? (int)(baseScore * (currentCombo * 0.5f)) : 0;
        int totalScore = baseScore + comboBonus;
        
        GameManager.Instance.AddScore(totalScore);
        
        // Show floating score
        UIManager.Instance?.ShowScorePopup(spawnPos, totalScore);
        
        // Show combo if > 1
        if (currentCombo > 1)
        {
            UIManager.Instance?.ShowCombo(currentCombo);
        }

        // FLASH AND VANISH ANIMATION
        EmojiVisuals v1 = e1.GetComponentInChildren<EmojiVisuals>();
        EmojiVisuals v2 = e2.GetComponentInChildren<EmojiVisuals>();

        if (v1 != null) v1.PlayFlash(0.05f);
        if (v2 != null) v2.PlayFlash(0.05f);

        // INSTANTLY disable collision
        DisablePhysics(e1.gameObject);
        DisablePhysics(e2.gameObject);

        // 1. ANTICIPATION (Squash)
        Vector3 squashScale = new Vector3(1.2f, 0.8f, 1f);
        LeanTween.scale(e1.gameObject, Vector3.Scale(e1.transform.localScale, squashScale), 0.05f).setEaseInQuad();
        LeanTween.scale(e2.gameObject, Vector3.Scale(e2.transform.localScale, squashScale), 0.05f).setEaseInQuad();

        // 2. IMPACT (Snap to center)
        LeanTween.move(e1.gameObject, spawnPos, 0.1f).setEaseInQuad().setDelay(0.05f);
        LeanTween.move(e2.gameObject, spawnPos, 0.1f).setEaseInQuad().setDelay(0.05f);
        
        // Material/Shader effects...
        Renderer r1 = e1.GetComponentInChildren<Renderer>();
        Renderer r2 = e2.GetComponentInChildren<Renderer>();
        
        if (r1 == null || r2 == null) return; // Safety

        Material m1 = r1.material;
        Material m2 = r2.material;
        
        if (m1.shader.name != "Custom/SwirlMerge") m1.shader = mergeShader ?? Shader.Find("Custom/SwirlMerge");
        if (m2.shader.name != "Custom/SwirlMerge") m2.shader = mergeShader ?? Shader.Find("Custom/SwirlMerge");

        LeanTween.value(0, 10, 0.15f).setDelay(0.05f).setOnUpdate((float val) => {
            m1.SetFloat("_SwirlAmount", val);
            m2.SetFloat("_SwirlAmount", -val);
        });
        
        LeanTween.value(0, 1, 0.15f).setDelay(0.05f).setOnUpdate((float val) => {
            m1.SetFloat("_ImplodeAmount", val);
            m2.SetFloat("_ImplodeAmount", val);
        });

        LeanTween.delayedCall(0.15f, () => {
            e1.gameObject.SetActive(false);
            e2.gameObject.SetActive(false);
            
            // 3. BLAST (Particle + Ripple Shockwave)
            if (EffectsManager.Instance != null)
                EffectsManager.Instance.PlayMergeEffect(spawnPos, Color.yellow);
            
            SpawnRipple(spawnPos);
            
            #if UNITY_ANDROID || UNITY_IOS
            if (SettingsManager.HapticsEnabled) Handheld.Vibrate();
            #endif
            
            if (nextLevel < evolutionChain.Count)
            {
                // 4. BIRTH (Overshoot spawn)
                SpawnNextEmoji(nextLevel, spawnPos);
            }

            ReturnToPool(e1.gameObject);
            ReturnToPool(e2.gameObject);
        });
    }

    private void DisablePhysics(GameObject obj)
    {
        var col = obj.GetComponent<Collider2D>();
        var rb = obj.GetComponent<Rigidbody2D>();
        if (col) col.enabled = false;
        if (rb) rb.simulated = false;
    }

    private void ReturnToPool(GameObject obj)
    {
        if (EmojiPool.Instance != null)
            EmojiPool.Instance.ReturnEmoji(obj);
        else
            Destroy(obj);
    }

    private void SpawnNextEmoji(int level, Vector3 position)
    {
        GameObject newEmojiObj;
        if (EmojiPool.Instance != null)
            newEmojiObj = EmojiPool.Instance.GetEmoji(position, Quaternion.identity);
        else
            newEmojiObj = Instantiate(emojiPrefab, position, Quaternion.identity);

        Emoji newEmoji = newEmojiObj.GetComponent<Emoji>();
        newEmoji.Initialize(evolutionChain[level]);
        newEmoji.SetPhysics(true);

        // OVERSHOOT BIRTH
        float baseScale = evolutionChain[level].scale;
        newEmojiObj.transform.localScale = Vector3.zero;
        
        LeanTween.scale(newEmojiObj, Vector3.one * baseScale * 1.25f, 0.2f).setEaseOutQuad().setOnComplete(() => {
            LeanTween.scale(newEmojiObj, Vector3.one * baseScale, 0.15f).setEaseInOutQuad();
        });
        
        EmojiVisuals visuals = newEmojiObj.GetComponent<EmojiVisuals>();
        if (visuals != null) visuals.PlayMergeGlow(0.6f);
        
        AudioManager.Instance.PlaySFX("Merge");
    }

    private void SpawnRipple(Vector3 position)
    {
        if (rippleSprite == null) return;

        // Layer 1: The fast inner core "punch"
        CreateRippleLayer(position, 4f, 0.25f, 0.7f, LeanTweenType.easeOutQuad);
        
        // Layer 2: The larger, slower expanding shockwave
        LeanTween.delayedCall(0.05f, () => {
            CreateRippleLayer(position, 8f, 0.5f, 0.4f, LeanTweenType.easeOutCirc);
        });
    }

    private void CreateRippleLayer(Vector3 pos, float targetScale, float duration, float startAlpha, LeanTweenType ease)
    {
        GameObject ripple;
        if (ripplePool.Count > 0)
        {
            ripple = ripplePool.Dequeue();
            ripple.SetActive(true);
        }
        else
        {
            ripple = new GameObject("MergeRipple_Layer");
            ripple.AddComponent<SpriteRenderer>();
        }

        ripple.transform.position = new Vector3(pos.x, pos.y, -0.1f);
        ripple.transform.localScale = Vector3.zero;
        
        SpriteRenderer sr = ripple.GetComponent<SpriteRenderer>();
        sr.sprite = rippleSprite;
        sr.color = new Color(1, 1, 1, startAlpha);
        sr.sortingOrder = 50;

        // Animate Scale
        LeanTween.scale(ripple, Vector3.one * targetScale, duration).setEase(ease);
        
        // Animate Alpha
        LeanTween.value(ripple, startAlpha, 0f, duration).setOnUpdate((float val) => {
            if (sr != null) sr.color = new Color(1, 1, 1, val);
        }).setOnComplete(() => {
            ripple.SetActive(false);
            ripplePool.Enqueue(ripple);
        });
    }
}
