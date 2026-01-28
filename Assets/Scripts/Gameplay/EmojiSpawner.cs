using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

public class EmojiSpawner : MonoBehaviour
{
    public GameObject emojiPrefab;
    public Transform spawnPoint;
    public float minX = -4f, maxX = 4f;
    
    private Emoji currentEmoji;
    private bool canDrop = true;
    private EmojiData nextEmojiData;
    private LineRenderer previewLine;

    public bool HasCurrentEmoji() => currentEmoji != null && canDrop;

    void Start()
    {
        // Don't spawn yet, wait for Game Start
    }

    public void CleanUp()
    {
        StopAllCoroutines();
        currentEmoji = null;
        canDrop = true;
    }

    public void RestartSpawner()
    {
        StopAllCoroutines();
        if (currentEmoji != null) Destroy(currentEmoji.gameObject);
        
        canDrop = true;
        PrepareNextEmoji();
        SpawnEmoji();
    }

    void Awake()
    {
        previewLine = gameObject.AddComponent<LineRenderer>();
        previewLine.startWidth = 0.05f;
        previewLine.endWidth = 0.05f;
        previewLine.positionCount = 2;
        previewLine.material = new Material(Shader.Find("Sprites/Default"));
        previewLine.startColor = new Color(1, 1, 1, 0.2f); // Faint white
        previewLine.endColor = new Color(1, 1, 1, 0f); // Fades to transparent at bottom
        previewLine.enabled = false;
    }

    void Update()
    {
        if (!GameManager.Instance.IsGameActive || GameManager.Instance.IsPaused || currentEmoji == null || !canDrop) 
        {
            if (previewLine != null) previewLine.enabled = false;
            return;
        }

        // DYNAMIC LIMITS: Calculate limits based on camera width
        // Screen.width is the full width, we want the world units
        float screenWidthUnits = Camera.main.orthographicSize * 2 * Camera.main.aspect;
        float halfWidth = screenWidthUnits / 2f;
        
        // Adjust these margins to match your wall thickness (e.g., 0.5f)
        float wallMargin = 0.5f; 
        float dynamicMinX = -halfWidth + wallMargin;
        float dynamicMaxX = halfWidth - wallMargin;

        // Move spawner with mouse/touch
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float x = Mathf.Clamp(mousePos.x, dynamicMinX, dynamicMaxX);
        
        // SMOOTH MOVEMENT: We update spawnPoint and Emoji
        spawnPoint.position = new Vector3(x, spawnPoint.position.y, 0f);
        currentEmoji.transform.position = spawnPoint.position;

        // Update Preview Line
        if (previewLine != null)
        {
            previewLine.enabled = true;
            previewLine.SetPosition(0, spawnPoint.position);
            previewLine.SetPosition(1, new Vector3(spawnPoint.position.x, -8f, 0f)); // Fixed bottom Y
        }

        // Ensure clicking UI doesn't drop the emoji
        if (Input.GetMouseButtonDown(0))
        {
            // NEW: Prevent drop if hammer is active
            if (HammerPowerUp.Instance != null && HammerPowerUp.Instance.IsHammerActive) return;

            if (!IsPointerOverUI() && currentEmoji != null)
            {
                if (previewLine != null) previewLine.enabled = false;
                DropEmoji();
            }
        }
    }

    private bool IsPointerOverUI()
    {
        if (UIManager.Instance != null) return UIManager.Instance.IsPointerOverUI();
        
        return UnityEngine.EventSystems.EventSystem.current != null && 
               UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
    }

    private void PrepareNextEmoji()
    {
        int randomIndex = Random.Range(0, 3);
        nextEmojiData = MergeManager.Instance.evolutionChain[randomIndex];
        
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateNextEmojiPreview(nextEmojiData.faceTexture);
    }

    private void SpawnEmoji()
    {
        Vector3 pos = spawnPoint.position;
        pos.z = 0f;
        
        GameObject obj;
        if (EmojiPool.Instance != null)
        {
            obj = EmojiPool.Instance.GetEmoji(pos, Quaternion.identity);
        }
        else
        {
            obj = Instantiate(emojiPrefab, pos, Quaternion.identity);
        }

        currentEmoji = obj.GetComponent<Emoji>();
        currentEmoji.Initialize(nextEmojiData);
        currentEmoji.transform.position = pos;
        currentEmoji.SetPhysics(false);
        
        obj.transform.localScale = Vector3.zero;
        LeanTween.scale(obj, Vector3.one * nextEmojiData.scale, 0.2f).setEaseOutBack();
        
        PrepareNextEmoji();
    }

    private void DropEmoji()
    {
        canDrop = false;
        
        // 1. NEUTRALIZE DRIFT: Stop current position and ensure rotation is vertical
        currentEmoji.transform.position = new Vector3(spawnPoint.position.x, spawnPoint.position.y, 0f);
        
        // Only reset Z rotation (keep visuals' Y rotation)
        Vector3 rot = currentEmoji.transform.eulerAngles;
        currentEmoji.transform.rotation = Quaternion.Euler(rot.x, rot.y, 0f);

        // 2. ENABLE PHYSICS
        currentEmoji.SetPhysics(true);
        currentEmoji = null;
        
        AudioManager.Instance.PlaySFX("Drop");
        StartCoroutine(WaitAndSpawn());
    }

    IEnumerator WaitAndSpawn()
    {
        yield return new WaitForSeconds(0.5f); // Faster pacing
        canDrop = true;
        SpawnEmoji();
    }
}
