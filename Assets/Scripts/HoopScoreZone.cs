using UnityEngine;

public class HoopScoreZone : MonoBehaviour
{
    [SerializeField] private float minDownwardVelocity = -0.2f;

    private void OnTriggerEnter(Collider other)
    {
        ARBasketballBall ball = other.GetComponentInParent<ARBasketballBall>(); if (ball == null) return;
        Rigidbody rb = ball.GetComponent<Rigidbody>(); if (rb == null) return;
        if (rb.linearVelocity.y > minDownwardVelocity) return;

        ball.Score();
    }
}