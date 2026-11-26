using System.Collections.Generic;
using UnityEngine;


public class StageEnemies : MonoBehaviour
{
    public float scrollSpeed = 1.0f; // Speed at which the enemies scroll down the screen   
    private List<Transform> enemyList = new List<Transform>(); // List to hold the enemy transforms

    private void Awake()
    {
        // Populate the enemyList with all child transforms of this GameObject
        foreach (Transform enemy in transform)
        {
            enemy.gameObject.SetActive(false);
            enemyList.Add(enemy);
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);

        // Scroll the enemies down the screen
        for (int i= enemyList.Count - 1; i >= 0; i--)
        {
            var enemy = enemyList[i];

            if (ActivationZone.Instance.IsInActivationZone(enemy.position))
            {
                enemy.gameObject.SetActive(true);
                enemy.SetParent(ActivationZone.Instance.transform);
                enemyList.RemoveAt(i);
            }
        }
    }

}
