using UnityEngine;

public class DiveDriftEnemy : EnemyBase
{
    private enum State
    {
        Advance,   // 前進
        DriftAway, // 上方向に離脱
    }
    private State state;

    [SerializeField] private float advanceLine = -3f;
    [SerializeField] private float driftGravity = 9.8f;
    [SerializeField] private Vector2 advancedVelocity;
    private Vector2 currentVelocity;
    private EnemyShooter shooter;

    protected override void Start()
    {
        base.Start();
        state = State.Advance;
        currentVelocity = startVelocity;
        shooter = GetComponent<EnemyShooter>();
    }

    protected override void Update()
    {
        base.Update();

        rb.linearVelocity = currentVelocity;
    }

    protected override void UpdateState()
    {
        switch (state)
        {
            case State.Advance:
                AdvanceMove();
                break;
            case State.DriftAway:
                DriftAwayMove();
                break;
        }
    }

    private void AdvanceMove()
    {
        if (transform.position.y < advanceLine)
        {
            float xVel = (playerTransform != null && transform.position.x < playerTransform.position.x)
                ? advancedVelocity.x : -advancedVelocity.x;
            currentVelocity = new Vector2(xVel, advancedVelocity.y);
            state = State.DriftAway;

            if (shooter != null)
            {
                shooter.FireOnceAtPlayer();
            }
        }
    }

    private void DriftAwayMove()
    {
        currentVelocity.y += driftGravity * Time.deltaTime;
    }
}
