using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnCondition
{
    public GameObject itemPrefab;             // 出現させるアイテムのプレハブ
    public List<GameObject> targetEnemies;  // アイテムを出現させる条件に含まれる敵のリスト
    [HideInInspector] public int currentKillCount = 0; // 現在の撃破数（エディタには表示しない）
    [HideInInspector] public int requiredKillCount;    // 必要撃破数（エディタには表示しない）
}

public class ItemSpawnManager : MonoBehaviour
{
    [Header("Spawn Conditions")]
    [SerializeField] private List<SpawnCondition> spawnConditions; // 複数のアイテム出現条件を管理するリスト

    private void Start()
    {
        if (spawnConditions == null) return;

        // すべてのアイテム出現条件について設定を行う
        foreach (var condition in spawnConditions)
        {
            if (condition == null || condition.targetEnemies == null) continue;

            // アイテムを出現させるために必要な撃破数を設定する
            condition.requiredKillCount = condition.targetEnemies.Count;

            // 各条件の敵リストにある敵の死亡イベントに HandleEnemyDeath を登録する
            foreach (var enemy in condition.targetEnemies)
            {
                if (enemy == null) continue;

                // 敵のスクリプト（Enemy.cs）を取得し、成功した場合にのみ OnDeath に登録する
                if (enemy.TryGetComponent<EnemyBase>(out var enemyScript))
                {
                    enemyScript.OnDeath += (enemyObject) => HandleEnemyDeath(enemyObject, condition);
                    //enemyScript.OnDeath += delegate (GameObject enemyObject)
                    //{
                    //    HandleEnemyDeath(enemyObject, condition);
                    //};
                }
            }
        }
    }

    private void HandleEnemyDeath(GameObject enemy, SpawnCondition condition)
    {
        if (condition == null || condition.targetEnemies == null) return;

        // 倒された敵がターゲットリストに含まれている場合に処理を実行する
        if (condition.targetEnemies.Contains(enemy))
        {
            condition.currentKillCount++;          // 該当条件の撃破カウントを増やす
            condition.targetEnemies.Remove(enemy);   // リストから倒された敵を削除する

            // 必要な撃破数に達したらアイテムを生成する
            if (condition.currentKillCount >= condition.requiredKillCount)
            {
                Vector3 spawnPos = enemy != null ? enemy.transform.position : transform.position;
                SpawnItem(condition, spawnPos);
                condition.currentKillCount = 0;      // カウントをリセットする
            }
        }
    }

    private void SpawnItem(SpawnCondition condition, Vector3 spawnPosition)
    {
        if (condition == null || condition.itemPrefab == null) return;

        // アイテムを指定位置に生成する
        Instantiate(condition.itemPrefab, spawnPosition, Quaternion.identity);
    }
}