using UnityEngine;

public class EnemyBoss : EnemyBase
{
    [SerializeField] private float descendingSpeed = 1f;
    [SerializeField] private float descendingLimit = 3f;
    [SerializeField] private float horizontalSpeed = 2f;
    [SerializeField] private float horizontalLimit = 1.2f;
    [SerializeField] private Vector2 furyPosition = new Vector2(0f, 2f);
    [SerializeField] private float moveToFuryPositionLerpFactor = 0.8f;
    [SerializeField] private BoxCollider2D primaryCollider;
    [SerializeField] private BoxCollider2D secondaryCollider;
    [SerializeField] private BossWeaponSystem bossWeaponSystem;

    private int totalCannons;
    private int destroyedCannonsCount;
    private EnemyBossCannon[] cannons;

    private enum State
    {
        Descending,
        Horizontal,
        MovingToFuryPosition,
        Fury,
    }

    private State state;

    protected override void Start()
    {
        base.Start();
        state = State.Descending;
        rb.linearVelocity = Vector2.down * descendingSpeed;
        primaryCollider.enabled = false;
        secondaryCollider.enabled = false;
        if (bossWeaponSystem != null)
        {
            bossWeaponSystem.enabled = false;
        }

        cannons = GetComponentsInChildren<EnemyBossCannon>();
        totalCannons = cannons.Length;
        foreach (var cannon in cannons)
        {
            cannon.OnDeath += HandleCannonBroken;
        }
    }

    protected override void UpdateState()
    {
        switch (state)
        {
            case State.Descending:
                DescendingMove();
                break;
            case State.Horizontal:
                HorizontalMove();
                break;
            case State.MovingToFuryPosition:
                MovingToFuryPositionMove();
                break;
            case State.Fury:
                FuryMove();
                break;
        }
    }

    private void DescendingMove()
    {
        if (transform.position.y < descendingLimit)
        {
            float xVelocity = playerTransform != null && playerTransform.position.x > transform.position.x
                ? horizontalSpeed : -horizontalSpeed;
            rb.linearVelocity = new Vector2(xVelocity, 0f);
            state = State.Horizontal;
        }
    }

    private void HorizontalMove()
    {
        if (Mathf.Abs(transform.position.x) > horizontalLimit)
        {
            rb.linearVelocity = new Vector2(-rb.linearVelocity.x, 0f);
            transform.position = new Vector3(
                Mathf.Sign(transform.position.x) * horizontalLimit,
                transform.position.y,
                transform.position.z);
        }

        if (destroyedCannonsCount >= totalCannons)
        {
            state = State.MovingToFuryPosition;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void HandleCannonBroken(GameObject cannon)
    {
        destroyedCannonsCount++;
    }

    private void MovingToFuryPositionMove()
    {
        float distanceToFuryPosition = Vector2.Distance(transform.position, furyPosition);
        if (distanceToFuryPosition > 0.1f)
        {
            float moveStep = moveToFuryPositionLerpFactor * Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, furyPosition, moveStep);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * 1.5f, moveStep);
        }
        else
        {
            state = State.Fury;
            primaryCollider.enabled = true;
            secondaryCollider.enabled = true;
            if (bossWeaponSystem != null)
            {
                bossWeaponSystem.enabled = true;
            }
        }
    }

    private void FuryMove()
    {
    }
}
