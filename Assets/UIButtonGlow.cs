using UnityEngine;
using UnityEngine.UI;
// Alias so we *definitely* use the UI Outline, not QuickOutline
using UIOutline = UnityEngine.UI.Outline;

[RequireComponent(typeof(Button))] // optional, remove if it's not a Button
public class UIButtonGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    public Color glowColor = Color.yellow;
    public float glowThickness = 8f;
    public bool animateGlow = true;
    public float pulseSpeed = 2f;

    private UIOutline outline;   // <-- UI Outline, not QuickOutline
    private float pulseTimer;

    void Start()
    {
        // Ensure there's a Graphic (Image/Text) to outline
        if (GetComponent<Graphic>() == null)
            gameObject.AddComponent<Image>(); // or Text/TMP_Text if you prefer

        outline = GetComponent<UIOutline>();
        if (outline == null) outline = gameObject.AddComponent<UIOutline>();

        // Initial look
        outline.effectColor = glowColor;
        outline.effectDistance = new Vector2(glowThickness, glowThickness);
        outline.useGraphicAlpha = true;
        outline.enabled = true;
    }

    void Update()
    {
        if (!animateGlow || outline == null) return;

        pulseTimer += Time.deltaTime * pulseSpeed;
        float a = (Mathf.Sin(pulseTimer) + 1f) * 0.5f; // 0..1
        var c = glowColor; 
        c.a = Mathf.Lerp(0.3f, 1f, a);
        outline.effectColor = c;
    }

    public void EnableGlow()  { if (outline) outline.enabled = true; }
    public void DisableGlow() { if (outline) outline.enabled = false; }
}
