using UnityEngine;

// <summary>
// オブジェクトを下方向にスクロールさせるスクリプト
public class Scroller : MonoBehaviour
{
    // スクロール速度
    [SerializeField]private float speed;

    private void Update()
    {
        // 下方向にスクロールさせる
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }
}
