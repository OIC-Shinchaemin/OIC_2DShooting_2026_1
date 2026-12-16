using UnityEngine;

public class EnemyChaser : EnemyBase
{
    private enum State
    {
        Advance,
        Chase,
        ReAdvance,
    }

    [SerializeField] private float advanceDuration = 3f;
    [SerializeField] private float chaseDuration = 8f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float rotateSpeed = 90f;

    private State state;
    private float stateTimer;

    protected override void Start()
    {
        base.Start();
        state = State.Advance;
        stateTimer = advanceDuration;
        rb.linearVelocity = -transform.up * speed;
    }

    protected override void UpdateState()
    {
        switch (state)
        {
            case State.Advance:
                AdvanceMove();
                break;
            case State.Chase:
                ChaseMove();
                break;
            case State.ReAdvance:
                ReAdvanceMove();
                break;
        }
    }

    private void AdvanceMove()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            state = State.Chase;
            stateTimer = chaseDuration;
        }
    }

    private void ChaseMove()
    {
        if (playerTransform != null)
        {
            Vector2 currentDirection = -transform.up;
            Vector2 directionToPlayer = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            float cross = currentDirection.x * directionToPlayer.y - currentDirection.y * directionToPlayer.x;
            float dot = Mathf.Clamp(Vector2.Dot(currentDirection, directionToPlayer), -1f, 1f);
            float angle = Mathf.Acos(dot) * Mathf.Rad2Deg;
            float rotateAngle = Mathf.Min(rotateSpeed * Time.deltaTime, angle);
            float turnDirection = Mathf.Sign(cross);
            if (turnDirection == 0f && dot < 0f)
            {
                turnDirection = 1f;
            }
            transform.Rotate(0f, 0f, turnDirection * rotateAngle);
        }

        rb.linearVelocity = -transform.up * speed;
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            state = State.ReAdvance;
        }
    }

    private void ReAdvanceMove()
    {
        rb.linearVelocity = -transform.up * speed;
    }
}
