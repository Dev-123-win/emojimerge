using UnityEngine;
using System.Collections.Generic;

public class EmojiPool : MonoBehaviour
{
    public static EmojiPool Instance;

    public GameObject emojiPrefab;
    public int initialPoolSize = 30;

    private Queue<GameObject> pool = new Queue<GameObject>();
    private List<GameObject> activeEmojis = new List<GameObject>();

    void Awake()
    {
        Instance = this;
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateNewPoolObject();
        }
    }

    private void CreateNewPoolObject()
    {
        GameObject obj = Instantiate(emojiPrefab, transform);
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    public GameObject GetEmoji(Vector3 position, Quaternion rotation)
    {
        if (pool.Count == 0)
        {
            CreateNewPoolObject();
        }

        GameObject obj = pool.Dequeue();
        
        if (obj == null) 
        {
            return GetEmoji(position, rotation);
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        
        var col = obj.GetComponent<Collider2D>();
        if (col) col.enabled = true;

        obj.SetActive(true);
        activeEmojis.Add(obj); // Track it
        return obj;
    }

    public void ReturnAllActive()
    {
        // Copy list to avoid modification while iterating
        List<GameObject> toReturn = new List<GameObject>(activeEmojis);
        foreach (GameObject obj in toReturn)
        {
            ReturnEmoji(obj);
        }
        activeEmojis.Clear();
    }

    public void ReturnEmoji(GameObject obj)
    {
        if (obj == null) return;
        
        if (activeEmojis.Contains(obj))
            activeEmojis.Remove(obj);
        
        // Reset state
        Emoji emoji = obj.GetComponent<Emoji>();
        if (emoji != null)
        {
            emoji.isMerged = false;
            emoji.SetPhysics(false); // Helper to disable RB
            
            // force collider off immediately
            var col = obj.GetComponent<Collider2D>();
            if (col) col.enabled = false;
        }
        
        // Move far away instantly to prevent frame-perfect collisions
        obj.transform.position = new Vector3(1000, 1000, 0); 
        
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        pool.Enqueue(obj);
    }
}
