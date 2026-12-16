using UnityEngine;

[System.Serializable]
public class Weapon
{
    public Vector2 offset;
    public float angle;

    // プレイヤーのショットを発射する
    public void Fire(GameObject pBullet, Vector3 origin, float shotSpeed, Transform parent)
    {
        Vector3 spawnPos = origin + (Vector3)offset;
        Vector2 fireDir = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
        GameObject bullet = GameObject.Instantiate(pBullet, spawnPos, Quaternion.Euler(0f, 0f, angle), parent);
        BulletHandler bulletHandler = bullet.GetComponent<BulletHandler>();
        bulletHandler?.SetForce(fireDir * shotSpeed);
    }

    // ターゲットに向けて発射する
    public void FireAtTarget(GameObject shotPrefab, Vector3 origin, Transform target, float shotSpeed, Transform shotParent)
    {
        if (target == null)
        {
            return;
        }

        Vector3 spawnPosition = origin + (Vector3)offset;
        Vector2 fireDirection = (target.position - spawnPosition).normalized;
        FireInDirection(shotPrefab, spawnPosition, fireDirection, shotSpeed, shotParent);
    }

    // 指定した方向に発射する
    public void FireForward(GameObject shotPrefab, Vector3 origin, Vector2 direction, float shotSpeed, Transform shotParent)
    {
        FireInDirection(shotPrefab, origin, direction, shotSpeed, shotParent);
    }

    private void FireInDirection(GameObject shotPrefab, Vector3 spawnPosition, Vector2 fireDirection, float shotSpeed, Transform shotParent)
    {
        GameObject shot = GameObject.Instantiate(shotPrefab, spawnPosition, Quaternion.identity, shotParent);
        Rigidbody2D shotRb = shot.GetComponent<Rigidbody2D>();
        if (shotRb != null)
        {
            shotRb.linearVelocity = fireDirection.normalized * shotSpeed;
        }
    }
}