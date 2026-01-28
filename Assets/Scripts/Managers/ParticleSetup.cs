using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ParticleSetup : MonoBehaviour
{
    private void Awake()
    {
        // Auto-run if connected (Editor Only)
        #if UNITY_EDITOR
        if (transform.Find("MergeParticles") == null)
        {
            CreateMergeParticles();
        }
        #endif
    }

    #if UNITY_EDITOR
    [ContextMenu("Create Merge Particle System")]
    public void CreateMergeParticles()
    {
        // Create the GameObject
        GameObject go = new GameObject("MergeParticles");
        go.transform.SetParent(this.transform);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();

        // Main Module
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.duration = 1.0f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 10f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
        main.gravityModifier = 1.0f;
        main.maxParticles = 100;
        main.playOnAwake = false;

        // Emission
        var emission = ps.emission;
        emission.enabled = false; // We use burst via code or manual Emit, but actually we want a Burst configuration
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.0f, 20, 30) });

        // Shape
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;

        // Size over Lifetime
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0.0f, 1.0f);
        curve.AddKey(1.0f, 0.0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1.0f, curve);

        // Renderer
        psr.material = new Material(Shader.Find("Particles/Standard Unlit"));
        
        // Connect to EffectsManager
        EffectsManager em = GetComponent<EffectsManager>();
        if (em == null) em = gameObject.AddComponent<EffectsManager>();
        em.mergeParticlePrefab = ps;

        Debug.Log("Created 'MergeParticles' and assigned to EffectsManager!");
    }
    #endif
}
