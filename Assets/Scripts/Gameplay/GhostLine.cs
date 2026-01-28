using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GhostLine : MonoBehaviour
{
    private LineRenderer lr;
    public EmojiSpawner spawner; 
    public float yLimit = -4.5f; // Floor Y position

    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        
        // Make it dashed/transparent via material settings if needed
    }

    void Update()
    {
        // Only show the line if we have an emoji ready to drop
        bool shouldShow = spawner != null && 
                         GameManager.Instance.IsGameActive && 
                         !GameManager.Instance.IsPaused && 
                         spawner.gameObject.activeInHierarchy &&
                         spawner.HasCurrentEmoji(); // New check we will add to spawner

        lr.enabled = shouldShow;

        if (shouldShow)
        {
            // Start the line slightly below the spawner so it doesn't show through the emoji
            Vector3 startPos = spawner.transform.position;
            startPos.y -= 0.5f; // Adjust based on emoji radius

            RaycastHit2D hit = Physics2D.Raycast(startPos, Vector2.down, 20f, LayerMask.GetMask("Default"));
            
            float targetY = yLimit;
            if (hit.collider != null && hit.collider.gameObject != spawner.gameObject)
            {
                targetY = hit.point.y;
            }

            lr.SetPosition(0, startPos);
            lr.SetPosition(1, new Vector3(startPos.x, targetY, 0));
        }
    }
}
