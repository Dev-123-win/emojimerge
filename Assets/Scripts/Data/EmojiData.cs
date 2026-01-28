using UnityEngine;

[CreateAssetMenu(fileName = "New Emoji", menuName = "Merge Fusion/Emoji Data")]
public class EmojiData : ScriptableObject
{
    public string emojiName;
    public int level; 
    public Texture2D faceTexture;
    public float scale = 1.0f;
    public int scoreValue = 10;
}
