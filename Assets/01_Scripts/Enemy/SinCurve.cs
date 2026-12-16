using UnityEngine;

/// <summary>
/// 現在のX移動を保ったまま、サイン波の横揺れ（差分オフセット）を加えるコンポーネント。
/// </summary>
public class SinCurve : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.8f;
    [SerializeField] private float frequency = 3f;

    private float timer;
    private float prevOffsetX;

    private void Update()
    {
        timer += Time.deltaTime;
        float currentOffsetX = Mathf.Sin(timer * frequency) * amplitude;
        float deltaX = currentOffsetX - prevOffsetX;
        prevOffsetX = currentOffsetX;

        transform.position += new Vector3(deltaX, 0f, 0f);
    }
}
