using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Enemy03 : EnemyBase
{
    [SerializeField] private float[] advanceLine;
    [SerializeField] private Vector2[] advancedVelocity;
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
                BackMove();
                break;
            default:
                break;
        }
    }
    private void AdvanceMove()
    {
        if (transform.position.y < advanceLine[0])
        {
            float xVel = transform.position.x < playerTransform.position.x
                ? advancedVelocity[0].x : -advancedVelocity[0].x;
            currentVelocity = new Vector2(xVel, advancedVelocity[0].y);
            // stateÇDriftAwayÇ…ïœçX
            state = State.State1;
        }
    }
    private void BackMove()
    {
        if (transform.position.y > advanceLine[1])
        {
            currentVelocity = advancedVelocity[1];
            // stateÇReAdvanceMoveÇ…ïœçX
            state = State.State2;
        }
    }  
}
