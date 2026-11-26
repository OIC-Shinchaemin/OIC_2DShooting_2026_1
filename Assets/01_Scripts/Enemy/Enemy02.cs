using UnityEngine;

public class Enemy02 : EnemyBase
{
    [SerializeField] private float advanceLine = -3f;
    [SerializeField] private float driftGravity = 9.8f;
    [SerializeField] private Vector2 advancedVelocity;
    [SerializeField] private Vector2 currentVelocity;

    protected override void Start()
    {
        base.Start();
        currentVelocity = startVelocity;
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
            // Advanced 
            case State.State0:
                AdvanceMove();
                break;
            // DriftAway
            case State.State1:
                DriftAwayMove();
                break;
            default:
                break;
        }
    }
    private void AdvanceMove()
    {
        if (transform.position.y < advanceLine)
        {
            float xVel = transform.position.x < playerTransform.position.x
                ? advancedVelocity.x : -advancedVelocity.x;
            currentVelocity = new Vector2(xVel, advancedVelocity.y);
            // state‚ðDriftAway‚É•ÏX
            state = State.State1;
        }
    }
    private void DriftAwayMove()
    {
        currentVelocity.y += driftGravity * Time.deltaTime;
    }
}
