using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class Deadline : MonoBehaviour
{
    private Dictionary<Emoji, float> emojiTimers = new Dictionary<Emoji, float>();
    public float threshold = 3.0f;
    
    private List<Emoji> toRemove = new List<Emoji>();
    
    // Line Renderer for always-visible danger line
    private LineRenderer lineRenderer;
    private Color originalColor = new Color(1, 0, 0, 0.3f); // Faint Red
    private bool isWarningActive = false;
    
    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = originalColor;
        lineRenderer.endColor = originalColor;
        
        // Horizontal line based on object position
        lineRenderer.SetPosition(0, new Vector3(-10, transform.position.y, 0));
        lineRenderer.SetPosition(1, new Vector3(10, transform.position.y, 0));
        
        // HIDE BY DEFAULT
        lineRenderer.enabled = false;
    }

    void Update()
    {
        if (emojiTimers.Count == 0 && isWarningActive)
        {
            StopWarning();
            return;
        }

        toRemove.Clear();
        float maxTimer = 0f;

        foreach (var pair in emojiTimers)
        {
            if (pair.Key == null || !pair.Key.gameObject.activeInHierarchy)
            {
                toRemove.Add(pair.Key);
                continue;
            }

            // Only count if physically stopped/simulated
            if (pair.Key.GetComponent<Rigidbody2D>().simulated)
            {
                emojiTimers[pair.Key] += Time.deltaTime;
                float t = emojiTimers[pair.Key];
                
                if (t > maxTimer) maxTimer = t;

                if (t >= threshold)
                {
                    GameManager.Instance.GameOver();
                    return; // Stop processing
                }
            }
        }
        
        // Optimize dictionary modification
        for (int i = 0; i < toRemove.Count; i++)
        {
            emojiTimers.Remove(toRemove[i]);
        }

        // Handle Warning Effects
        if (maxTimer > 1.0f)
        {
            float urgency = (maxTimer - 1.0f) / (threshold - 1.0f); // 0 to 1
            PlayWarningEffect(urgency);
        }
        else if (isWarningActive)
        {
            StopWarning();
        }
    }

    private void PlayWarningEffect(float urgency)
    {
        isWarningActive = true;
        
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            float flashSpeed = 5f + (urgency * 25f); 
            float alpha = 0.4f + Mathf.Sin(Time.time * flashSpeed) * 0.4f;
            Color flashColor = Color.Lerp(originalColor, Color.red, urgency);
            flashColor.a = alpha;
            
            lineRenderer.startColor = flashColor;
            lineRenderer.endColor = flashColor;

            // Vibrate width
            float width = 0.1f + (Mathf.Sin(Time.time * 50f) * 0.05f * urgency);
            lineRenderer.startWidth = width;
            lineRenderer.endWidth = width;
        }

        // 2. Music Pitch Escalation
        if (AudioManager.Instance != null && AudioManager.Instance.musicSpeaker != null)
        {
            AudioManager.Instance.musicSpeaker.pitch = 1.0f + (urgency * 0.15f);
        }
    }

    private void StopWarning()
    {
        isWarningActive = false;
        if (lineRenderer != null) 
        {
            lineRenderer.enabled = false;
            lineRenderer.startColor = originalColor;
            lineRenderer.endColor = originalColor;
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
        }
        if (AudioManager.Instance != null && AudioManager.Instance.musicSpeaker != null)
        {
            AudioManager.Instance.musicSpeaker.pitch = 1.0f;
        }
    }

    private Vector3 originalScale; // No longer needed for LineRenderer but kept for compatibility

    void Start()
    {
        if (lineRenderer != null) originalScale = lineRenderer.transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return; // Ignore trigger colliders
        
        Emoji emoji = collision.GetComponent<Emoji>();
        if (emoji != null && !emojiTimers.ContainsKey(emoji))
        {
            emojiTimers.Add(emoji, 0f);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Emoji emoji = collision.GetComponent<Emoji>();
        if (emoji != null && emojiTimers.ContainsKey(emoji))
        {
            emojiTimers.Remove(emoji);
        }
    }
}
