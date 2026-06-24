using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARController : MonoBehaviour
{
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private Camera arCamera;

    [SerializeField] private GameObject[] placeablePrefabs;
    [SerializeField] private GameObject pointerPrefab;

    [SerializeField] private Material[] swappableMaterials;

    [SerializeField] private float rotationStep = 15;
    [SerializeField] private float scaleStep = 0.1f;
    [SerializeField] private float minScale = 0.05f;
    [SerializeField] private float maxScale = 3f;
    
    private int selectedPrefabIndex;
    public PlacedObject selectedObject;
    
    private readonly List<ARRaycastHit> arHits = new List<ARRaycastHit>();
    private readonly List<PlacedObject> placedObjects = new List<PlacedObject>();
    
    public PlacedObject SelectedObject => selectedObject;
    public int PlacedCount => placedObjects.Count;
    public Material[] SwappableMaterials => swappableMaterials;
    
    public event Action<PlacedObject> OnObjectSelected;
    public event Action OnSelectionCleared;
    public event Action OnPlacedObjectsChanged;

    private void Update()
    {
        UpdatePointer();
        
        if (TryGetPointerPlaced(out Vector2 screenPos) && !IsPointerOverUI())
        {
            HandleInput(screenPos);
        }
    }

    private void UpdatePointer()
    {
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        bool valid = arRaycastManager.Raycast(screenCenter, arHits, TrackableType.PlaneWithinPolygon);
        
        pointerPrefab.SetActive(valid);
        
        if (valid)
        {
            Pose pose = arHits[0].pose;
            pointerPrefab.transform.SetPositionAndRotation(pose.position, pose.rotation);
        }
    }

    private void HandleInput(Vector2 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hitInfo))
        {
            PlacedObject placed = hitInfo.collider.GetComponentInParent<PlacedObject>();
            if (placed != null)
            {
                SelectObject(placed);
                return;
            }
        }

        if (arRaycastManager.Raycast(screenPos, arHits, TrackableType.PlaneWithinPolygon))
        {
            ClearSelection();
            PlaceObject(arHits[0].pose);
        }
    }

    private void PlaceObject(Pose pose)
    {
        GameObject go = Instantiate(placeablePrefabs[selectedPrefabIndex], pose.position, pose.rotation);
        PlacedObject placed = go.GetComponent<PlacedObject>();
        if (placed == null)
        {
            placed = go.AddComponent<PlacedObject>();
        }
        
        placedObjects.Add(placed);
        OnPlacedObjectsChanged?.Invoke();
    }

    public void ClearSelection()
    {
        if (selectedObject != null)
        {
            selectedObject.SetSelected(false);
            selectedObject = null;
            OnSelectionCleared?.Invoke();
        }
    }

    private void SelectObject(PlacedObject placed)
    {
        if (selectedObject == placed) return;
        
        ClearSelection();
        
        selectedObject = placed;
        selectedObject.SetSelected(true);
        OnObjectSelected?.Invoke(selectedObject);
    }

    public void ClearAll()
    {
        foreach (PlacedObject obj in placedObjects)
        {
            if (obj != null) Destroy(obj.gameObject);
        }
        
        placedObjects.Clear();
        selectedObject = null;
        OnSelectionCleared?.Invoke();
        OnPlacedObjectsChanged?.Invoke();
    }

    private bool TryGetPointerPlaced(out Vector2 position)
    {
        Pointer pointer = Pointer.current;
        if (pointer != null && pointer.press.wasPressedThisFrame)
        {
            position = pointer.position.ReadValue();
            return true;
        }
        
        position = default;
        return false;
    }

    public void RotateSelected(float direction)
    {
        if (selectedObject != null)
        {
            selectedObject.transform.Rotate(Vector3.up, direction * rotationStep);
        }
    }

    public void SetSelectedMaterial(int materialIndex)
    {
        if (selectedObject != null && materialIndex >= 0 && materialIndex < swappableMaterials.Length)
        {
            selectedObject.SetMaterial(swappableMaterials[materialIndex]);
        }
    }
    
    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    public void SetSelectedPrefab(int index)
    {
        selectedPrefabIndex = Mathf.Clamp(index, 0, placeablePrefabs.Length - 1);
    }

    public void DeleteSelected()
    {
        if (selectedObject == null) return;
        
        placedObjects.Remove(selectedObject);
        Destroy(selectedObject.gameObject);
        selectedObject = null;
        OnSelectionCleared?.Invoke();
        OnPlacedObjectsChanged?.Invoke();
    }
}
