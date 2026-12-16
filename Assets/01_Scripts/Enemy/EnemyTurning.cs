using UnityEngine;

public class EnemyTurning : EnemyBase
{
    private enum State
    {
        Straight,
        Turning,
        ReStraight,
    }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float turnDirection = -1f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 150f;
    [SerializeField] private float straightDuration = 0.7f;
    [SerializeField] private float rotateAngle = 360f;

    private State state;
    private float stateTimer;
    private float rotatedAngle;

    protected override void Start()
    {
        base.Start();
        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position;
            transform.rotation = spawnPoint.rotation;
        }

        state = State.Straight;
        stateTimer = straightDuration;
        rb.linearVelocity = -transform.up * moveSpeed;
    }

    protected override void UpdateState()
    {
        switch (state)
        {
            case State.Straight:
                StraightMove();
                break;
            case State.Turning:
                TurningMove();
                break;
            case State.ReStraight:
                ReStraightMove();
                break;
        }
    }

    private void StraightMove()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            state = State.Turning;
            rotatedAngle = 0f;
        }
    }

    private void TurningMove()
    {
        float rotationThisFrame = turnSpeed * Time.deltaTime;
        transform.Rotate(0f, 0f, turnDirection * rotationThisFrame);
        rotatedAngle += rotationThisFrame;
        rb.linearVelocity = -transform.up * moveSpeed;

        if (rotatedAngle >= rotateAngle)
        {
            state = State.ReStraight;
        }
    }

    private void ReStraightMove()
    {
        rb.linearVelocity = -transform.up * moveSpeed;
    }
}
