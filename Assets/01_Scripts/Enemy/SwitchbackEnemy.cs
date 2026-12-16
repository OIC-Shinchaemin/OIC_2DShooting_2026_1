using UnityEngine;

public class SwitchbackEnemy : EnemyBase
{
    private enum State
    {
        Advance,   // 初回の下降
        Back,      // 上昇後退
        ReAdvance, // 再下降
    }
    private State state;

    [SerializeField] private float turnBackLineY = -3f;
    [SerializeField] private Vector2 backVelocity = new Vector2(1f, 3f);
    [SerializeField] private float reAdvanceLineY = 4f;
    [SerializeField] private Vector2 reAdvanceVelocity = new Vector2(0f, -5f);
    private Vector2 currentVelocity;

    protected override void Start()
    {
        base.Start();
        state = State.Advance;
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
            case State.Advance:
                AdvanceMove();
                break;
            case State.Back:
                BackMove();
                break;
            case State.ReAdvance:
                break;
        }
    }

    private void AdvanceMove()
    {
        if (transform.position.y < turnBackLineY)
        {
            float xVel = (playerTransform != null && transform.position.x < playerTransform.position.x)
                ? backVelocity.x : -backVelocity.x;
            currentVelocity = new Vector2(xVel, backVelocity.y);
            // stateをBackに変更
            state = State.Back;
        }
    }

    private void BackMove()
    {
        if (transform.position.y > reAdvanceLineY)
        {
            currentVelocity = reAdvanceVelocity;
            // stateをReAdvanceに変更
            state = State.ReAdvance;
        }
    }
}