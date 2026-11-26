using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ActivationZone : MonoBehaviour
{
    public static ActivationZone Instance { get; private set; }
    public BoxCollider2D boxCollider;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
        boxCollider = GetComponent<BoxCollider2D>();
    }

    public bool IsInActivationZone(Vector3 pos)
    {
        return boxCollider.bounds.Contains(pos);
    }
}
