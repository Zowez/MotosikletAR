using UnityEngine;

public class ARPartTagger : MonoBehaviour
{
    [Header("Referanslar")]
    public Camera arCamera;
    public InfoPanelUI infoPanelUI;

    private PartInfoPanel lastSelected;

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        Ray ray = arCamera.ScreenPointToRay(touch.position);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            // Tıklanan objenin üzerinde veya parent'ında PartInfoPanel var mı?
            PartInfoPanel part = hit.collider.GetComponentInParent<PartInfoPanel>();

            if (part != null)
            {
                // Önceki seçimi kaldır
                if (lastSelected != null && lastSelected != part)
                    lastSelected.HideHighlight();

                part.ShowHighlight();
                lastSelected = part;

                // UI paneli göster
                infoPanelUI.ShowPanel(part.GetPartInfo());
            }
            else
            {
                // Boş yere tıklandı, paneli kapat
                ClosePanel();
            }
        }
        else
        {
            ClosePanel();
        }
    }

    void ClosePanel()
    {
        if (lastSelected != null)
        {
            lastSelected.HideHighlight();
            lastSelected = null;
        }
        infoPanelUI.HidePanel();
    }
}
