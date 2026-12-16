// こんにちは！Gemini 4 です。2Dシューティング開発、一緒に楽しく頑張りましょう！
using UnityEngine;

public class PlayerMissile : Projectile
{
    [Header("エフェクト")]
    [SerializeField] private ParticleSystem particlePrefab;
    [SerializeField] private Vector2 smokeOffset = new Vector2(0f, -0.35f);

    [Header("設定")]
    [SerializeField] private int damage = 3;              // ミサイルのダメージ
    [SerializeField] private float initialDelay = 0.4f;  // この秒数の間、下に下降する
    [SerializeField] private float speed = 20f;          // ミサイルの速度
    [SerializeField] private float deceleration = 12f;   // ミサイルの減速度
    [SerializeField] private float rotateSpeed = 180f;   // ミサイルの旋回速度

    private float timer;
    private Transform target;
    private ParticleSystem particleInstance;

    private enum State
    {
        Descending, // 下に下降中
        LockOn,     // ロックオンする瞬間
        Homing,     // ホーミングしながら進む
    }
    private State state;

    protected override void OnAwake()
    {
        state = State.Descending;
        timer = 0;

        if (particlePrefab != null)
        {
            particleInstance = Instantiate(particlePrefab, transform);
            particleInstance.transform.localPosition = new Vector3(smokeOffset.x, smokeOffset.y, 0f);
        }
    }

    protected override void Update()
    {
        // エリア外チェックを行うために基底クラスの Update メソッドを呼び出す
        base.Update();

        // ミサイルの独自の動き
        switch (state)
        {
            case State.Descending:
                DescendMove();
                break;
            case State.LockOn:
                LockOnTarget();
                break;
            case State.Homing:
                HomingMove();
                break;
        }
    }

    protected override void HandleImpact(EnemyBase enemy)
    {
        // 敵にダメージを与える処理
        enemy.TakeDamage(GetDamageAmount(), explosionPrefab);
        DestroyMissile();
    }

    protected override void DestroyProjectile()
    {
        DestroyMissile();
    }

    // 下降中の動き
    private void DescendMove()
    {
        timer += Time.deltaTime;
        if (timer >= initialDelay)
        {
            state = State.LockOn;
        }
        rb.linearVelocity += (Vector2)(-transform.up * deceleration * Time.deltaTime);
    }

    // ターゲットをロックオンする
    private void LockOnTarget()
    {
        rb.linearVelocity = (Vector2)transform.up * speed;
        state = State.Homing;

        if (particleInstance != null)
        {
            particleInstance.Play();
        }

        SelectRandomTarget();
    }

    // アクティブな敵の中からランダムにターゲットを選択する
    private void SelectRandomTarget()
    {
        if (ActivationZone.Instance.transform.childCount == 0) { return; }
        int index = Random.Range(0, ActivationZone.Instance.transform.childCount);
        target = ActivationZone.Instance.transform.GetChild(index);
    }

    // ホーミング中の動き
    private void HomingMove()
    {
        // ターゲットが存在しない場合、直進する
        if (!target) { return; }

        Vector3 directionToTarget = (target.position - transform.position).normalized;
        RotateTowards(directionToTarget);
        MoveForward();
    }

    private void RotateTowards(Vector3 directionToTarget)
    {
        Vector3 currentDirection = transform.up;
        float cross = currentDirection.x * directionToTarget.y
            - currentDirection.y * directionToTarget.x;
        float turnDirection = Mathf.Sign(cross);
        float dot = Mathf.Clamp(currentDirection.x * directionToTarget.x
            + currentDirection.y * directionToTarget.y, -1f, 1f);
        float angleToTarget = Mathf.Rad2Deg * Mathf.Acos(dot);
        float rotationStep = Mathf.Min(rotateSpeed * Time.deltaTime, angleToTarget);
        transform.Rotate(0f, 0f, turnDirection * rotationStep);
    }

    private void MoveForward()
    {
        rb.linearVelocity = transform.up * speed;
    }

    private void DestroyMissile()
    {
        if (particleInstance != null)
        {
            particleInstance.transform.SetParent(null, true);
            particleInstance.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Destroy(particleInstance.gameObject, particleInstance.main.startLifetime.constantMax);
        }

        base.DestroyProjectile();
    }

    // 抽象メソッドの実装
    protected override int GetDamageAmount()
    {
        //return (int)damage;
        // return Mathf.RoundToInt(damage);
        return damage;
    }
}
