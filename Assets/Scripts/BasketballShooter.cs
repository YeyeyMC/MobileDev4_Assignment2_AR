using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BasketballShooter : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float shootForce = 8f;
    [SerializeField] private float upwardForce = 2.5f;
    [SerializeField] private float maxDragPixels = 350f;
    [SerializeField] private float ballLifeTime = 8f;
    
    private readonly List<GameObject> activeBalls = new();
    private bool canShoot;
    private bool dragging;
    private Vector2 dragStart;
    
    private void Update()
    {
        if (!canShoot) return;

        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        Vector2 screenPos = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame && !IsPointerOverUI())
        {
            dragging = true;
            dragStart = screenPos;
        }
        else if (pointer.press.wasReleasedThisFrame && dragging)
        {
            dragging = false;
            Shoot(dragStart, screenPos);
        }
    }
    
    private void Shoot(Vector2 start, Vector2 end)
    {
        Vector2 drag = start - end;
        float power = Mathf.Clamp01(drag.magnitude / maxDragPixels);
        if (power < 0.08f) return;

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : arCamera.transform.position + arCamera.transform.forward * 0.35f - arCamera.transform.up * 0.2f;
        GameObject ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
        activeBalls.Add(ball);

        ARBasketballBall ballScript = ball.GetComponent<ARBasketballBall>();
        if (ballScript != null) ballScript.Init(gameManager, ballLifeTime);

        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 direction = arCamera.transform.forward + Vector3.up * upwardForce;
            rb.AddForce(direction.normalized * (shootForce * power), ForceMode.Impulse);
            rb.AddTorque(new Vector3(drag.y, -drag.x, 0f) * 0.03f, ForceMode.Impulse);
        }
    }

    public void SetCanShoot(bool value)
    {
        canShoot = value;
        dragging = false;
    }

    public void ClearBalls()
    {
        foreach (GameObject ball in activeBalls)
        {
            if (ball != null) Destroy(ball);
        }
        activeBalls.Clear();
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
