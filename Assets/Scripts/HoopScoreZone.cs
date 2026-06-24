using UnityEngine;

public class HoopScoreZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        ARBasketballBall ball = other.GetComponentInParent<ARBasketballBall>();
        if (ball != null) ball.Score();
    }
}
