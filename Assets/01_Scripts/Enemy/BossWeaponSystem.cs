using UnityEngine;

public class BossWeaponSystem : MonoBehaviour
{
    [Header("ボス弾幕の設定")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private float shotSpeed = 4f;
    [SerializeField] private int numberOfShots = 6;
    [SerializeField] private float circleRadius = 1f;
    [SerializeField] private float shotInterval = 0.1f;
    [SerializeField] private float rotateRSpeed = -10f;
    [SerializeField] private float rotateLSpeed = 10f;

    private float shotTimer;
    private float currentRotationR;
    private float currentRotationL;

    private void Update()
    {
        if (shotPrefab == null || numberOfShots <= 0)
        {
            return;
        }

        shotTimer -= Time.deltaTime;
        currentRotationR += rotateRSpeed * Time.deltaTime;
        currentRotationL += rotateLSpeed * Time.deltaTime;

        if (shotTimer <= 0f)
        {
            FireShots(currentRotationR);
            FireShots(currentRotationL);
            shotTimer = shotInterval;
        }
    }

    private void FireShots(float rotation)
    {
        float angleStep = 360f / numberOfShots;
        for (int i = 0; i < numberOfShots; i++)
        {
            float angle = rotation + angleStep * i;
            Vector2 direction = new Vector2(
                Mathf.Cos(Mathf.Deg2Rad * angle),
                Mathf.Sin(Mathf.Deg2Rad * angle));
            Vector3 spawnPosition = transform.position + (Vector3)(direction * circleRadius);
            GameObject shot = Instantiate(shotPrefab, spawnPosition, Quaternion.identity);
            Rigidbody2D shotRb = shot.GetComponent<Rigidbody2D>();
            if (shotRb != null)
            {
                shotRb.linearVelocity = direction * shotSpeed;
            }
        }
    }
}