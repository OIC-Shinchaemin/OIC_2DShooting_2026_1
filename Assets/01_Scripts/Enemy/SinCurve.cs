using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SinCurve : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.8f;
    [SerializeField] private float frequency = 3f;
    [SerializeField] private float initXPos;
    [SerializeField] private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initXPos = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        transform.position = new Vector3(initXPos + +Mathf.Sin(timer * frequency) * amplitude, transform.position.y, transform.position.z);
    }
}
