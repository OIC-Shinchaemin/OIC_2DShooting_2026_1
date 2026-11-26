using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] private int HP = 5;
    [SerializeField] protected Vector2 startVelocity;
    protected Rigidbody2D rb;
    protected Transform playerTransform;

    protected enum State 
    {
        State0,
        State1,
        State2,
        State3,
    }
    protected State state = State.State0;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = startVelocity;

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    protected virtual void Update()
    {
        if (!AreaCheck())
        {
            Destroy(gameObject);
        }

        UpdateState();
    }

    protected bool AreaCheck()
    {
        return ActivationZone.Instance.IsInActivationZone(transform.position);
    }

    protected virtual void UpdateState()
    {
        return;
    }
}
