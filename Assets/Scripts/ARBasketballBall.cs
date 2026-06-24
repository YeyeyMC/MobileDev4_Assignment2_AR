using UnityEngine;

public class ARBasketballBall : MonoBehaviour
{
    private GameManager gameManager;
    private bool touchedRim;
    private bool scored;
    private float lifeTimer;

    public bool IsCleanShot => !touchedRim;

    public void Init(GameManager manager, float lifeTime)
    {
        gameManager = manager;
        lifeTimer = lifeTime;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            if (!scored && gameManager != null) gameManager.RegisterMiss();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponentInParent<HoopRim>() != null)
        {
            touchedRim = true;
        }
    }

    public void Score()
    {
        if (scored) return;
        scored = true;
        if (gameManager != null) gameManager.RegisterScore(IsCleanShot);
        Destroy(gameObject, 1.2f);
    }
}
