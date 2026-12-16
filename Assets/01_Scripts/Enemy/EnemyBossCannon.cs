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

        Vector2 directionToPlayer = playerTransform.position - transform.position;
        float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg + 90f;
        float currentAngle = transform.eulerAngles.z;
        float nextAngle = Mathf.MoveTowardsAngle(
            currentAngle,
            targetAngle,
            rotateSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0f, 0f, nextAngle);
    }
}
