using UnityEngine;

[System.Serializable]
public class Weapon
{
    public Vector2 offset;
    public float angle;
    
    /// <summary>
    /// 発射！！！！！
    /// </summary>
    public void Fire(GameObject pBullet, Vector3 origin, float shotSpeed,Transform parent)
    {
        Vector3 spawnPos = origin + (Vector3)offset;
        Vector2 fireDir = Quaternion.Euler(0, 0, angle) * Vector2.up;

        GameObject bullet = GameObject.Instantiate(pBullet, spawnPos,
           Quaternion.Euler(0, 0, angle),parent);

        BulletHandler bh = bullet.GetComponent<BulletHandler>();

        bh?.SetForce(fireDir * shotSpeed);
    }
}
