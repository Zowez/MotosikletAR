using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanelUI : MonoBehaviour
{
    [Header("UI Elemanları")]
    public GameObject panelRoot;
    public TextMeshProUGUI partNameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI maintenanceTipText;
    public Button closeButton;

    void Start()
    {
        SetupAnchors();
        panelRoot.SetActive(false);
        if (closeButton != null)
            closeButton.onClick.AddListener(HidePanel);
    }

    void SetupAnchors()
    {
        // Panel — ekranın altına yapış, tam genişlik
        RectTransform panelRT = panelRoot.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0f, 0f);
        panelRT.anchorMax = new Vector2(1f, 0f);
        panelRT.pivot = new Vector2(0.5f, 0f);
        panelRT.offsetMin = new Vector2(0, 0);
        panelRT.offsetMax = new Vector2(0, 0);
        panelRT.sizeDelta = new Vector2(0, 420);

        // Başlık
        if (partNameText != null)
        {
            RectTransform rt = partNameText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(30, 0);
            rt.offsetMax = new Vector2(-30, 0);
            rt.anchoredPosition = new Vector2(0, -30);
            rt.sizeDelta = new Vector2(-60, 70);
            partNameText.fontSize = 48;
            partNameText.fontStyle = FontStyles.Bold;
            partNameText.color = Color.white;
            partNameText.alignment = TextAlignmentOptions.TopLeft;
        }

        // Açıklama
        if (descriptionText != null)
        {
            RectTransform rt = descriptionText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(30, 0);
            rt.offsetMax = new Vector2(-30, 0);
            rt.anchoredPosition = new Vector2(0, -115);
            rt.sizeDelta = new Vector2(-60, 130);
            descriptionText.fontSize = 26;
            descriptionText.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            descriptionText.alignment = TextAlignmentOptions.TopLeft;
            descriptionText.enableWordWrapping = true;
        }

        // Bakım ipucu
        if (maintenanceTipText != null)
        {
            RectTransform rt = maintenanceTipText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(30, 0);
            rt.offsetMax = new Vector2(-30, 0);
            rt.anchoredPosition = new Vector2(0, -265);
            rt.sizeDelta = new Vector2(-60, 110);
            maintenanceTipText.fontSize = 24;
            maintenanceTipText.color = new Color(1f, 0.78f, 0.3f, 1f);
            maintenanceTipText.alignment = TextAlignmentOptions.TopLeft;
            maintenanceTipText.enableWordWrapping = true;
        }

        // Kapat butonu
        if (closeButton != null)
        {
            RectTransform rt = closeButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-20, -20);
            rt.sizeDelta = new Vector2(70, 70);
        }
    }

    public void ShowPanel(MotorcyclePart part)
    {
        panelRoot.SetActive(true);
        if (partNameText != null) partNameText.text = part.partName;
        if (descriptionText != null) descriptionText.text = part.description;
        if (maintenanceTipText != null) maintenanceTipText.text = "🔧 " + part.maintenanceTip;
    }

    public void HidePanel()
    {
        panelRoot.SetActive(false);
    }
}