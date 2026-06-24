using UnityEngine;

public class ARBasketballBall : MonoBehaviour
{
    [SerializeField] private float destroyBelowY = -2f;
    [SerializeField] private float missAfterSeconds = 3f;

    private GameManager gameManager;
    private bool touchedRim;
    private bool scored;
    private bool missed;
    private bool initialized;

    private float lifeTimer;
    private float missTimer;

    public bool IsCleanShot => !touchedRim;

    public void Init(GameManager manager, float lifeTime)
    {
        gameManager = manager;
        lifeTimer = lifeTime;
        missTimer = missAfterSeconds;

        touchedRim = false;
        scored = false;
        missed = false;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;
        if (scored) return;

        lifeTimer -= Time.deltaTime;
        missTimer -= Time.deltaTime;

        if (!missed && missTimer <= 0f)
        {
            RegisterMissOnce();
        }

        if (transform.position.y < destroyBelowY || lifeTimer <= 0f)
        {
            RegisterMissOnce();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!initialized) return;

        if (collision.collider.GetComponentInParent<HoopRim>() != null)
        {
            touchedRim = true;
        }
    }

    public void Score()
    {
        if (!initialized) return;
        if (scored || missed) return;

        scored = true;

        if (gameManager != null)
            gameManager.RegisterScore(IsCleanShot);

        Destroy(gameObject, 0.25f);
    }

    private void RegisterMissOnce()
    {
        if (scored || missed) return;

        missed = true;

        if (gameManager != null)
            gameManager.RegisterMiss();
    }
}