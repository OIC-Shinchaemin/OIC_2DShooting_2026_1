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

    private float timer;
    private State state;

    protected override void Start()
    {
        base.Start();
        state = State.Advance;
        timer = advanceDuration;
        rb.linearVelocity = Vector2.down * speed;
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
                break;
        }
    }

    private void UpdateStateTimer(State nextState, float nextDuration = 0f)
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            state = nextState;
            if (nextDuration > 0f)
            {
                timer = nextDuration;
            }
        }
    }

    private void AdvanceMove()
    {
        UpdateStateTimer(State.Chase, chaseDuration);
    }

    private void ChaseMove()
    {
        UpdateStateTimer(State.ReAdvance);
        if (state == State.ReAdvance)
        {
            return;
        }

        RotateTowardsPlayer();
        MoveForward();
    }

    private void RotateTowardsPlayer()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector2 currentDirection = -transform.up;
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
        float cross = currentDirection.x * directionToPlayer.y
            - currentDirection.y * directionToPlayer.x;
        float dot = Mathf.Clamp(Vector2.Dot(currentDirection, directionToPlayer), -1f, 1f);
        float angleToPlayer = Mathf.Acos(dot) * Mathf.Rad2Deg;
        float rotateAngle = Mathf.Min(rotateSpeed * Time.deltaTime, angleToPlayer);
        float turnDirection = Mathf.Sign(cross);

        if (turnDirection == 0f && dot < 0f)
        {
            turnDirection = 1f;
        }

        transform.Rotate(0f, 0f, turnDirection * rotateAngle);
    }

    private void MoveForward()
    {
        rb.linearVelocity = -transform.up * speed;
    }
}
