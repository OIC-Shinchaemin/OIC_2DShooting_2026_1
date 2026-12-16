using UnityEngine;

// 投射物（弾・ミサイルなど）の共通基底クラス（Rigidbody2Dを必須とする）
[RequireComponent(typeof(Rigidbody2D))]
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] protected GameObject explosionPrefab; // 着弾・消滅時に生成する爆発エフェクトのプレハブ
    protected Rigidbody2D rb; // 物理移動を制御するRigidbody2Dコンポーネント

    private void Awake()
    {
        // Rigidbody2Dを取得し、派生クラス用の初期化フックを呼び出す
        rb = GetComponent<Rigidbody2D>();
        OnAwake();
    }

    // 派生クラスが必要に応じて Awake 処理を追加できるようにする
    protected virtual void OnAwake() { }

    protected virtual void Update()
    {
        // エリア外チェック。エリア外に出た場合は破棄
        if (!AreaCheck())
        {
            DestroyProjectile();
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        // 敵に当たった場合の処理
        if (other.TryGetComponent<EnemyBase>(out var enemy))
        {
            HandleImpact(enemy);
        }
        // プレイヤーに当たった場合の処理
        else if (other.TryGetComponent<PlayerController>(out var player))
        {
            HandleImpact(player);
        }
    }

    // 敵と衝突した際のデフォルト処理（派生クラスでオーバーライド可能）
    protected virtual void HandleImpact(EnemyBase enemy)
    {
        Debug.Log("Enemy impacted");
    }

    // プレイヤーと衝突した際のデフォルト処理（派生クラスでオーバーライド可能）
    protected virtual void HandleImpact(PlayerController player)
    {
        Debug.Log("Player impacted");
    }

    // 投射物を破棄する処理（派生クラスで拡張可能）
    protected virtual void DestroyProjectile()
    {
        Destroy(gameObject);
    }

    // 現在の位置が有効エリア内にあるかを判定する
    protected bool AreaCheck()
    {
        return ActivationZone.Instance.IsInActivationZone(transform.position);
    }

    protected abstract int GetDamageAmount(); // ダメージ量を取得する抽象メソッド
}