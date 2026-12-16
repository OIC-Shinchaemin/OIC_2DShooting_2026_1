using UnityEngine;

// TODO : 後で追加したいことあれば追加する
public class StraightEnemy : EnemyBase
{
    private EnemyShooter shooter;
    private bool firedShot;

    protected override void Start()
    {
        base.Start();
        shooter = GetComponent<EnemyShooter>();
    }

    protected override void Update()
    {
        base.Update();

        if (!firedShot && shooter != null && transform.position.y <= 0f)
        {
            shooter.FireOnceForward(Vector2.down);
            firedShot = true;
        }
    }
}
