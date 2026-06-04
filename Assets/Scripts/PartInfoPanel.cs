using UnityEngine;

[System.Serializable]
public class MotorcyclePart
{
    public string partName;
    [TextArea(3, 6)]
    public string description;
    public string maintenanceTip;
    public Sprite icon;
}

public class PartInfoPanel : MonoBehaviour
{
    [Header("Parça Bilgisi")]
    public MotorcyclePart partInfo;

    [Header("Pulse Efekti")]
    public PulseIndicator pulseIndicator;

    void Start()
    {
        // PulseIndicator yoksa otomatik ekle
        if (pulseIndicator == null)
        {
            pulseIndicator = gameObject.AddComponent<PulseIndicator>();
        }
    }

    public void ShowHighlight()
    {
        if (pulseIndicator != null)
            pulseIndicator.OnSelected();
    }

    public void HideHighlight()
    {
        if (pulseIndicator != null)
            pulseIndicator.OnDeselected();
    }

    public MotorcyclePart GetPartInfo()
    {
        return partInfo;
    }
}
