using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacementController : MonoBehaviour
{
    [Header("Referanslar")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public GameObject motorcyclePrefab;
    public GameObject placementIndicator; // zemin göstergesi (opsiyonel)

    [Header("Ayarlar")]
    public float modelScale = 0.01f;

    private GameObject spawnedMotorcycle;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private bool isPlaced = false;

    void Update()
    {
        if (isPlaced) return;

        // Ekran ortasından zemine ışın gönder
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            // Placement indicator göster
            if (placementIndicator != null)
            {
                placementIndicator.SetActive(true);
                placementIndicator.transform.position = hitPose.position;
                placementIndicator.transform.rotation = hitPose.rotation;
            }

            // Dokunma ile yerleştir
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                PlaceMotorcycle(hitPose);
            }
        }
        else
        {
            if (placementIndicator != null)
                placementIndicator.SetActive(false);
        }
    }

    void PlaceMotorcycle(Pose pose)
    {
        if (spawnedMotorcycle != null)
            Destroy(spawnedMotorcycle);

        spawnedMotorcycle = Instantiate(motorcyclePrefab, pose.position, pose.rotation);
        spawnedMotorcycle.transform.localScale = Vector3.one * modelScale;

        // Plane detection'ı kapat (performans için)
        planeManager.enabled = false;
        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(false);

        if (placementIndicator != null)
            placementIndicator.SetActive(false);

        isPlaced = true;
    }

    // UI butonu ile tekrar yerleştirmeye izin ver
    public void ResetPlacement()
    {
        isPlaced = false;
        planeManager.enabled = true;

        if (spawnedMotorcycle != null)
            Destroy(spawnedMotorcycle);
    }
}
