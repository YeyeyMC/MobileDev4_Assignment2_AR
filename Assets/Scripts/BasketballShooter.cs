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
    [SerializeField] private float ballLifeTime = 5f;

    private readonly List<GameObject> activeBalls = new();

    private bool canShoot;
    private bool dragging;
    private Vector2 dragStart;
    private GameObject readyBall;

    private void Update()
    {
        if (!canShoot) return;

        EnsureReadyBall();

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
            ShootReadyBall(dragStart, screenPos);
        }
    }

    private void LateUpdate()
    {
        if (canShoot && readyBall != null)
        {
            readyBall.transform.position = GetSpawnPosition();
            readyBall.transform.rotation = Quaternion.identity;
        }
    }

    private void EnsureReadyBall()
    {
        if (readyBall != null) return;

        readyBall = Instantiate(ballPrefab, GetSpawnPosition(), Quaternion.identity);

        Rigidbody rb = readyBall.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void ShootReadyBall(Vector2 start, Vector2 end)
    {
        Vector2 drag = start - end;
        float power = Mathf.Clamp01(drag.magnitude / maxDragPixels);

        if (power < 0.08f) return;

        GameObject ball = readyBall;
        readyBall = null;

        activeBalls.Add(ball);

        ARBasketballBall ballScript = ball.GetComponent<ARBasketballBall>();
        if (ballScript != null) ballScript.Init(gameManager, ballLifeTime);

        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            float horizontalAim = Mathf.Clamp(-drag.x / maxDragPixels, -0.35f, 0.35f);
            Vector3 direction = arCamera.transform.forward + arCamera.transform.right * horizontalAim + Vector3.up * upwardForce;

            rb.AddForce(direction.normalized * (shootForce * power), ForceMode.Impulse);
        }
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoint != null) return spawnPoint.position;
        return arCamera.transform.position + arCamera.transform.forward * 0.35f - arCamera.transform.up * 0.2f;
    }

    public void SetCanShoot(bool value)
    {
        canShoot = value;
        dragging = false;

        if (!canShoot && readyBall != null)
        {
            Destroy(readyBall);
            readyBall = null;
        }
    }

    public void ClearBalls()
    {
        if (readyBall != null)
        {
            Destroy(readyBall);
            readyBall = null;
        }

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