using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class EnemyShot : Projectile
{
    [SerializeField] private int damage = 1;

    protected override int GetDamageAmount()
    {
        return damage;
    }

    protected override void HandleImpact(EnemyBase enemy)
    {
    }

    protected override void HandleImpact(PlayerController player)
    {
        player.TakeDamage(GetDamageAmount());
        DestroyProjectile();
    }
}