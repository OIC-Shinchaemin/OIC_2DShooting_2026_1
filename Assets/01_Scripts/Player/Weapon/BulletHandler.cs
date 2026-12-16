using UnityEngine;

public class BulletHandler : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private int damage = 1;

    [SerializeField]
    private GameObject explosionPrefab;

    public void SetForce(Vector2 f)
    {
        rb.AddForce(f,ForceMode2D.Impulse);
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<EnemyBase>(out var enemy))
        {
            enemy.TakeDamage(damage, explosionPrefab);
            Destroy(gameObject);
        }
    }
}
