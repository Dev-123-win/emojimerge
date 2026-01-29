using UnityEngine;

public class ContainerBeautifier : MonoBehaviour
{
    [Header("Candy Colors")]
    public Color wallTopColor = new Color(0.2f, 0.7f, 1.0f);
    public Color wallBottomColor = new Color(0.05f, 0.15f, 0.4f);
    public Color rimColor = Color.white;
    public Shader candyShader; // Assign 'Custom/CandyContainer' in inspector

    [Header("Trim Settings")]
    public Color trimColor = new Color(0.35f, 0.18f, 0.08f); // Chocolate Brown
    public float trimThickness = 0.2f;

    void Awake()
    {
        // Automatically apply when the game starts
        Beautify();
    }

    [ContextMenu("Beautify Now")]
    public void Beautify()
    {
        Shader targetShader = candyShader ?? Shader.Find("Custom/CandyContainer");
        if (targetShader == null)
        {
            // Fallback check if shader is null
            // Try to find ANY shader with that name in the project
            targetShader = Shader.Find("Hidden/Internal-GUITexture"); // Fallback check
        }

        Material candyMat = new Material(targetShader ?? Shader.Find("Standard"));
        if (candyMat.shader.name == "Custom/CandyContainer")
        {
            candyMat.SetColor("_TopColor", wallTopColor);
            candyMat.SetColor("_BottomColor", wallBottomColor);
            candyMat.SetColor("_RimColor", rimColor);
            candyMat.SetFloat("_GlossPower", 4.0f);
        }

        Material trimMat = new Material(Shader.Find("Sprites/Default"));
        trimMat.color = trimColor;

        // Process all children RECURSIVELY
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in allRenderers)
        {
            // Don't apply to existing trims
            if (rend.gameObject.name == "AutoTrim") continue;

            rend.sharedMaterial = candyMat;
            Transform child = rend.transform;
            
            // Add a "Chocolate Cap" on top of pillars
            if (child.localScale.y > child.localScale.x) // It's a vertical pillar
            {
                AddTrim(child, trimMat, new Vector3(0, 0.51f, 0), new Vector3(1.1f, trimThickness / child.localScale.y, 1.1f));
            }
            // Add "Side Trims" to floor
            else if (child.localScale.x > child.localScale.y) // It's a horizontal floor
            {
                AddTrim(child, trimMat, new Vector3(0, -0.51f, 0), new Vector3(1.0f, trimThickness / child.localScale.y, 1.1f));
            }
        }
    }

    private void AddTrim(Transform parent, Material mat, Vector3 localPos, Vector3 localScale)
    {
        // Simple check to avoid double-adding trims if button clicked twice
        if (parent.Find("AutoTrim") != null) return;

        GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trim.name = "AutoTrim";
        DestroyImmediate(trim.GetComponent<Collider>()); // No physics for trims
        
        trim.transform.SetParent(parent);
        trim.transform.localPosition = localPos;
        trim.transform.localScale = localScale;
        trim.GetComponent<Renderer>().sharedMaterial = mat;
    }
}
