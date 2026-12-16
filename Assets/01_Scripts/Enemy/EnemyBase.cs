using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] private int HP = 5;
    [SerializeField] protected Vector2 startVelocity;
    public event Action<GameObject> OnDeath;

    protected Rigidbody2D rb;
    private SpriteRenderer sr;
    protected Transform playerTransform;

    [Header("ダメージを受けた時の設定")]
    [SerializeField] private Color flashColor = Color.red;
    private Color originalColor;
    private bool isFlashing = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        rb.linearVelocity = startVelocity;
        originalColor = sr.color;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    protected virtual void Update()
    {
        if (!AreaCheck())
        {
            Destroy(gameObject);
            return;
        }

        UpdateState();
    }

    private void OnDestroy()
    {
        OnDeath = null;
    }

    protected bool AreaCheck()
    {
        return ActivationZone.Instance.IsInActivationZone(transform.position);
    }

    protected virtual void UpdateState()
    {
        return;
    }

    protected void RotateTowards(Vector3 currentDirection, Vector3 directionToTarget, float rotateSpeed)
    {
        float cross = currentDirection.x * directionToTarget.y - currentDirection.y * directionToTarget.x;
        float turnDirection = Mathf.Sign(cross);
        float dot = Mathf.Clamp(currentDirection.x * directionToTarget.x + currentDirection.y * directionToTarget.y, -1f, 1f);
        float angleToTarget = Mathf.Rad2Deg * Mathf.Acos(dot);
        float rotationStep = Mathf.Min(rotateSpeed * Time.deltaTime, angleToTarget);
        transform.Rotate(0f, 0f, turnDirection * rotationStep);
    }

    public void TakeDamage(int damage, GameObject explosionPrefab = null)
    {
        HP = Mathf.Max(HP - damage, 0);
        if (HP <= 0)
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            OnDeath?.Invoke(gameObject);
            Destroy(gameObject);
        }
        else if (!isFlashing)
        {
            StartCoroutine(FlashCoroutine());
        }
    }

    private IEnumerator FlashCoroutine()
    {
        isFlashing = true;
        float elapsedTime = 0f;
        float flashDuration = 0.16f;
        float flashInterval = 0.02f;

        while (elapsedTime < flashDuration)
        {
            sr.color = (sr.color == originalColor) ? flashColor : originalColor;
            yield return new WaitForSeconds(flashInterval);
            elapsedTime += flashInterval;
        }

        sr.color = originalColor;
        isFlashing = false;
    }
}