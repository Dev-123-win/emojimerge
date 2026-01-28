using UnityEngine;

public class HammerPowerUp : MonoBehaviour
{
    public static HammerPowerUp Instance;
    public bool IsHammerActive { get; private set; }
    
    [Header("Testing")]
    public bool infiniteHammerMode = false; // Tick this in Unity for unlimited testing!

    void Awake()
    {
        Instance = this;
    }

    public void ActivateHammer()
    {
        // 1. TOGGLE OFF: If already active, deactivate it
        if (IsHammerActive)
        {
            IsHammerActive = false;
            UIManager.Instance?.SetHammerButtonVisual(false);
            return;
        }

        // 2. ACTIVATE: Check if player has hammers
        if (infiniteHammerMode || GameManager.Instance.HammerCount > 0)
        {
            IsHammerActive = true;
            UIManager.Instance?.SetHammerButtonVisual(true);
            
            // Visual feedback
            if (Camera.main != null) 
                LeanTween.value(Camera.main.gameObject, 0, 0.2f, 0.2f)
                    .setLoopPingPong(1)
                    .setOnUpdate((float val) => { });
        }
        else
        {
            // PLAYER IS OUT OF HAMMERS -> Suggest ad
            if (AdManager.Instance != null)
            {
                Debug.Log("Hammer empty. Showing rewarded ad...");
                AdManager.Instance.ShowRewarded();
            }
            else
            {
                Debug.LogWarning("AdManager missing - cannot reward hammer.");
            }
        }
    }

    void Update()
    {
        if (!IsHammerActive) return;

        // Change "Cursor" feel via scale or indicator
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit.collider != null)
            {
                Emoji emoji = hit.collider.GetComponent<Emoji>();
                if (emoji != null)
                {
                    PerformHammerSmash(emoji);
                }
            }
        }

        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) // Cancel
        {
            IsHammerActive = false;
            UIManager.Instance?.SetHammerButtonVisual(false);
        }
    }

    private void PerformHammerSmash(Emoji emoji)
    {
        IsHammerActive = false;
        UIManager.Instance?.SetHammerButtonVisual(false);
        Vector3 emojiPos = emoji.transform.position;

        // 1. WIND-UP & PANIC (Anticipation)
        // Scale up and shake the emoji like it's panicking
        LeanTween.scale(emoji.gameObject, emoji.transform.localScale * 1.4f, 0.15f).setEaseOutQuad();
        
        // Vibration using local position move
        Vector3 localPos = emoji.transform.localPosition;
        LeanTween.moveLocal(emoji.gameObject, localPos + (Vector3)Random.insideUnitCircle * 0.1f, 0.15f).setEaseShake(); 
        
        LeanTween.delayedCall(0.15f, () => {
            
            // 2. THE IMPACT (Strike)
            // 2a. Visual Flash & Shockwave
            EmojiVisuals visuals = emoji.GetComponentInChildren<EmojiVisuals>();
            if (visuals != null) visuals.PlayFlash(0.05f);

            SpawnSmashRipple(emojiPos);

            // 2b. PARTICLE BURST
            if (EffectsManager.Instance != null)
            {
                EffectsManager.Instance.PlayMergeEffect(emojiPos, Color.red);
                LeanTween.delayedCall(0.05f, () => EffectsManager.Instance.PlayMergeEffect(emojiPos, new Color(1, 0.4f, 0)));
            }

            // 2c. CRUSH ANIMATION (Fast & Crunchy)
            // Squash extremely flat then vanish
            LeanTween.scale(emoji.gameObject, new Vector3(2.0f, 0.15f, 1f), 0.07f).setEaseInQuad().setOnComplete(() => {
                if (emoji != null && emoji.gameObject != null)
                {
                    emoji.gameObject.SetActive(false);
                    if (EmojiPool.Instance != null)
                        EmojiPool.Instance.ReturnEmoji(emoji.gameObject);
                }
            });

            if (!infiniteHammerMode)
                GameManager.Instance.UseHammer();

            AudioManager.Instance.PlaySFX("HammerSmash");
            
            #if UNITY_ANDROID || UNITY_IOS
            if (SettingsManager.HapticsEnabled) Handheld.Vibrate();
            #endif
        });
    }

    private void SpawnSmashRipple(Vector3 position)
    {
        GameObject ripple = new GameObject("SmashRipple");
        ripple.transform.position = new Vector3(position.x, position.y, -0.2f);
        SpriteRenderer sr = ripple.AddComponent<SpriteRenderer>();
        // Re-use the ripple sprite from MergeManager if possible, or just default knob
        if (MergeManager.Instance != null) sr.sprite = MergeManager.Instance.rippleSprite;
        
        sr.color = new Color(1, 0, 0, 0.8f); // Red shockwave
        sr.sortingOrder = 60;

        ripple.transform.localScale = Vector3.zero;
        LeanTween.scale(ripple, Vector3.one * 7f, 0.3f).setEaseOutExpo();
        LeanTween.alpha(ripple, 0f, 0.3f).setEaseOutQuad().setOnComplete(() => Destroy(ripple));
    }
}
