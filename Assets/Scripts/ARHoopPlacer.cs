using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARHoopPlacer : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject hoopPrefab;
    [SerializeField] private GameObject placementPointer;
    [SerializeField] private Camera arCamera;
    [SerializeField] private float hoopDistanceFromCamera = 1.2f;
    [SerializeField] private float hoopYOffset = 0.05f;

    private readonly List<ARRaycastHit> hits = new();
    private GameObject currentHoop;

    public Transform HoopTransform => currentHoop == null ? null : currentHoop.transform;

    private void Update()
    {
        if (gameManager == null || gameManager.State != GameState.PlacingHoop)
        {
            if (placementPointer != null) placementPointer.SetActive(false);
            return;
        }

        UpdatePointer();

        Pointer pointer = Pointer.current;

        if (pointer == null)
        {
            Debug.Log("No Pointer.current detected");
            return;
        }

        if (!pointer.press.wasPressedThisFrame)
            return;

        if (IsPointerOverUI())
        {
            Debug.Log("Pointer is over UI");
            return;
        }

        Vector2 screenPos = pointer.position.ReadValue();
        Debug.Log("Pointer pressed at: " + screenPos);

        if (raycastManager == null)
        {
            Debug.LogError("ARRaycastManager is NULL");
            return;
        }

        if (raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("AR plane hit, placing hoop");
            PlaceHoop(hits[0].pose);
        }
        else
        {
            Debug.Log("No AR plane hit");
        }
    }

    private void UpdatePointer()
    {
        if (placementPointer == null) return;

        Vector2 center = new(Screen.width * 0.5f, Screen.height * 0.5f);
        bool valid = raycastManager.Raycast(center, hits, TrackableType.PlaneWithinPolygon);
        placementPointer.SetActive(valid);
        if (valid) placementPointer.transform.SetPositionAndRotation(hits[0].pose.position, hits[0].pose.rotation);
    }

    private void PlaceHoop(Pose pose)
    {
        ClearHoop();

        Vector3 pos = pose.position + Vector3.up * hoopYOffset;
        Quaternion rot = Quaternion.identity;

        if (arCamera != null)
        {
            Vector3 toCamera = arCamera.transform.position - pos;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude > 0.001f) rot = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
        }

        currentHoop = Instantiate(hoopPrefab, pos, rot);
        gameManager.OnHoopPlaced();
        Debug.Log("Hoop Placed");
    }

    public void ClearHoop()
    {
        if (currentHoop != null) Destroy(currentHoop);
        currentHoop = null;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}