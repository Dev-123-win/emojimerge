using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SafeAreaHandler : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement root;

    void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument != null)
        {
            root = uiDocument.rootVisualElement;
            ApplySafeArea();
        }
    }

    // Update in case of orientation changes (though game is locked to portrait)
    void Start()
    {
        ApplySafeArea();
    }

    public void ApplySafeArea()
    {
        if (root == null) return;

        Rect safeArea = Screen.safeArea;

        // Convert safe area from screen pixels to UI Toolkit panel coordinates
        // UI Toolkit roots usually match screen resolution, but Panel scale can vary.
        // We use RuntimePanelUtils to handle the conversion correctly.

        Vector2 leftTop = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(safeArea.xMin, Screen.height - safeArea.yMax));
        Vector2 rightBottom = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Screen.width - safeArea.xMax, safeArea.yMin));

        // Apply as padding to the root element
        root.style.paddingLeft = leftTop.x;
        root.style.paddingTop = leftTop.y;
        root.style.paddingRight = rightBottom.x;
        root.style.paddingBottom = rightBottom.y;
    }
}
