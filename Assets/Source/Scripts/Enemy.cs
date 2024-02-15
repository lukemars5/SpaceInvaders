using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyManager m_enemyManager;

    protected virtual void Awake()
    {
        m_enemyManager = FindObjectOfType<EnemyManager>();
    }

    public void Attack(GameObject weapon)
    {
        Instantiate(weapon, gameObject.transform.position, Quaternion.identity);
    }

    protected virtual void OnDestroy()
    {
        m_enemyManager.RemoveEnemy();
    }
}
