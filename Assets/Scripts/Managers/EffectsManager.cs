using UnityEngine;

public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance;
    public ParticleSystem mergeParticlePrefab;
    private ParticleSystem mergeParticlePool;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (mergeParticlePrefab != null)
        {
            // Create a pool instance (simple optimization)
            mergeParticlePool = Instantiate(mergeParticlePrefab, transform);
            mergeParticlePool.Stop();
        }
    }

    public void PlayMergeEffect(Vector3 position, Color color)
    {
        if (mergeParticlePool != null)
        {
            // Move the system to the position
            mergeParticlePool.transform.position = position;
            
            // Set the color dynamically based on the emoji merged
            var main = mergeParticlePool.main;
            main.startColor = color;
            
            // Emit particles
            mergeParticlePool.Play();
        }
    }
}
