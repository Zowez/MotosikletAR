using UnityEngine;

public class PulseIndicator : MonoBehaviour
{
    [Header("Halka Ayarları")]
    public float ringRadius = 0.08f;
    public float minScale = 0.85f;
    public float maxScale = 1.15f;
    public float pulseSpeed = 1.8f;
    public Shader alwaysOnTopShader;

    [Header("Renkler")]
    public Color normalColor = new Color(1f, 0.55f, 0f, 0.9f);   // turuncu
    public Color selectedColor = new Color(0f, 0.85f, 1f, 1f);     // cyan/mavi

    private LineRenderer lineRenderer;
    private Material ringMaterial;
    private float timer = 0f;
    private int segments = 48;
    private bool isSelected = false;

    void Start() { CreateRing(); }

    void CreateRing()
    {
        GameObject ringObj = new GameObject("RingVisual");
        ringObj.transform.SetParent(transform);
        ringObj.transform.localPosition = Vector3.zero;

        lineRenderer = ringObj.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = true;
        lineRenderer.positionCount = segments + 1;
        lineRenderer.startWidth = 0.006f;
        lineRenderer.endWidth = 0.006f;
        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;

        Shader shader = alwaysOnTopShader != null
            ? alwaysOnTopShader
            : Shader.Find("Custom/AlwaysOnTop");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        ringMaterial = new Material(shader);
        ringMaterial.color = normalColor;
        lineRenderer.material = ringMaterial;
        lineRenderer.startColor = normalColor;
        lineRenderer.endColor = normalColor;
    }

    void Update()
    {
        if (lineRenderer == null || Camera.main == null) return;

        Vector3 camForward = (transform.position - Camera.main.transform.position).normalized;
        Vector3 camRight = Vector3.Cross(Camera.main.transform.up, camForward).normalized;
        Vector3 camUp = Vector3.Cross(camForward, camRight).normalized;

        timer += Time.deltaTime * pulseSpeed;
        float t = (Mathf.Sin(timer) + 1f) / 2f;

        // Seçiliyken daha hızlı ve büyük pulse
        float speedMult = isSelected ? 2.5f : 1f;
        float scaleMult = isSelected ? 1.25f : 1f;
        float r = Mathf.Lerp(ringRadius * minScale, ringRadius * maxScale * scaleMult,
                             (Mathf.Sin(timer * speedMult) + 1f) / 2f);

        Vector3 center = transform.position;
        for (int i = 0; i <= segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            lineRenderer.SetPosition(i,
                center + camRight * Mathf.Cos(angle) * r + camUp * Mathf.Sin(angle) * r);
        }

        // Seçiliyken sabit parlak, seçili değilken alpha pulse
        Color activeColor = isSelected ? selectedColor : normalColor;
        float alpha = isSelected ? 1f : Mathf.Lerp(0.45f, 1f, t);
        activeColor.a = alpha;

        lineRenderer.startColor = activeColor;
        lineRenderer.endColor = activeColor;
        ringMaterial.color = activeColor;
    }

    public void OnSelected()
    {
        isSelected = true;
        lineRenderer.startWidth = 0.012f;
        lineRenderer.endWidth = 0.012f;
    }

    public void OnDeselected()
    {
        isSelected = false;
        lineRenderer.startWidth = 0.006f;
        lineRenderer.endWidth = 0.006f;
    }
}