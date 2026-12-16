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

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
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
}