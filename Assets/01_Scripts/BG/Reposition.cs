using UnityEngine;

// <summary>
// 画面の下端に到達したら、上端に移動させるスクリプト
public class Reposition : MonoBehaviour
{
    // SpriteRendererコンポーネントを取得するための変数
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Update()
    {
        // 画面の下端に到達したら、上端に移動させる
        if (transform.position.y < -spriteRenderer.bounds.size.y) {            
            transform.position += new Vector3(0, spriteRenderer.bounds.size.y * 2, 0);
        }

    }
}
