using UnityEngine;

public class Emoji : MonoBehaviour
{
    public EmojiData data;
    public bool isMerged = false;
    
    private Rigidbody2D rb;
    private CircleCollider2D col;
    private EmojiVisuals visuals;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        visuals = GetComponentInChildren<EmojiVisuals>();
        
        // SAFETY: Remove 3D Sphere Collider if it exists (it blocks 2D physics)
        SphereCollider sc = GetComponent<SphereCollider>();
        if (sc != null) Destroy(sc);

        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.simulated = false;
        }
    }

    public void Initialize(EmojiData emojiData)
    {
        if (emojiData == null) { Debug.LogError("Emoji initialized with null data!"); return; }
        
        data = emojiData;
        
        // Update the visuals (Mesh texture, etc.)
        if (visuals != null)
        {
            visuals.InitializeVisuals(data.faceTexture);
        }

        transform.localScale = Vector3.one * data.scale;
        
        // Force Z to zero for physics consistency
        Vector3 pos = transform.position;
        pos.z = 0f;
        transform.position = pos;
    }

    public void SetPhysics(bool enabled)
    {
        if (rb == null) return;
        
        rb.simulated = enabled;
        if (enabled)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.interpolation = RigidbodyInterpolation2D.None; // Prevent interpolation 'slide' on drop
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerged || !rb.simulated) return;

        Emoji other = collision.gameObject.GetComponent<Emoji>();
        
        if (visuals != null) visuals.PlayFlash(0.1f);

        if (other != null && !other.isMerged && other.data.level == data.level)
        {
            if (transform.position.y < other.transform.position.y || (transform.position.y == other.transform.position.y && transform.position.x < other.transform.position.x))
            {
                MergeManager.Instance.MergeEmojis(this, other);
            }
        }
    }

    void OnDisable()
    {
        // Prevent LeanTween leaks
        LeanTween.cancel(gameObject);
    }
}
