using UnityEngine;

public class BulletHandler : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    public void SetForce(Vector2 f)
    {
        rb.AddForce(f,ForceMode2D.Impulse);
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
