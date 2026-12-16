using UnityEngine;

public class EnemyBossCannon : EnemyBase
{
    [SerializeField] private float rotateSpeed = 90f;

    protected override void UpdateState()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;
        RotateTowards(transform.right, directionToPlayer, rotateSpeed);
    }
}