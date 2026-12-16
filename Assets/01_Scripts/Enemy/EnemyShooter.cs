using UnityEngine;

[RequireComponent(typeof(EnemyBase))]
public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Weapon weapon = new Weapon();
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private float shotSpeed = 5f;
    [SerializeField] private float fireInterval = 0.25f;
    [SerializeField] private Transform shotParent;
    [SerializeField] private bool isShooting = true;
    [SerializeField] private FireMode fireMode = FireMode.Player;
    [SerializeField] private Transform shotPoint;

    private Transform player;
    private float fireTimer;

    private enum FireMode
    {
        Player,
        Forward,
    }

    private void Awake()
    {
        if (shotParent == null)
        {
            GameObject parentObject = GameObject.Find("BulletParent");
            if (parentObject != null)
            {
                shotParent = parentObject.transform;
            }
        }
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("PlayerÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩÅB");
            // Debug.LogError("PlayerÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩÅB");
        }
    }

    private void Update()
    {
        if (!isShooting || shotPrefab == null || weapon == null)
        {
            return;
        }

        if (fireMode == FireMode.Player && player == null)
        {
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireInterval;
        }
    }

    private void Fire()
    {
        if (fireMode == FireMode.Player)
        {
            weapon.FireAtTarget(shotPrefab, transform.position, player, shotSpeed, shotParent);
            return;
        }

        Vector3 spawnPosition = shotPoint != null ? shotPoint.position : transform.position;
        Vector2 fireDirection = shotPoint != null ? shotPoint.right : transform.right;
        weapon.FireForward(shotPrefab, spawnPosition, fireDirection, shotSpeed, shotParent);
    }

    public void SetShooting(bool enable)
    {
        isShooting = enable;
    }

    public void FireOnceForward(Vector2 direction)
    {
        if (shotPrefab == null || weapon == null)
        {
            return;
        }

        Vector3 spawnPosition = shotPoint != null ? shotPoint.position : transform.position;
        weapon.FireForward(shotPrefab, spawnPosition, direction, shotSpeed, shotParent);
    }

    public void FireOnceAtPlayer()
    {
        if (shotPrefab == null || weapon == null || player == null)
        {
            return;
        }

        weapon.FireAtTarget(shotPrefab, transform.position, player, shotSpeed, shotParent);
    }
}
