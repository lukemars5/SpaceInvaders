using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float m_speed;

    public int EnemyCount { get; private set; }
    private const int k_rows = 6;
    private const int k_columns = 15;
    [SerializeField] private Enemy[] enemyPrefabs;

    [SerializeField] private GameObject[] m_projectiles;

    private Vector3 m_direction = Vector3.right;

    private const float k_spawnSpacing = 2f;

    [Header("Debug")]
    public bool m_isSpawningEnabled = true;

    void Start()
    {
        if (m_isSpawningEnabled)
        {
            float m_width = k_spawnSpacing * k_columns - 1;
            float m_height = k_spawnSpacing * k_rows - 1;
            Vector2 center = new Vector2(-m_width / 2, -m_height / 2);

            for (int row = 0; row < k_rows; row++)
            {
                Vector2 rowPosition = new Vector2(center.x, center.y + row * k_spawnSpacing);

                for (int column = 0; column < k_columns; column++)
                {
                    Enemy enemy = Instantiate(enemyPrefabs[row], transform);
                    Vector2 position = rowPosition;
                    position.x += column * k_spawnSpacing;
                    enemy.transform.localPosition = position;
                }
            }
        }

        object[] enemies = FindObjectsOfType(typeof(Enemy));
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyCount++;
        }
    }

    private void Update()
    {
        float leftEdge = Camera.main.ViewportToWorldPoint(Vector2.zero).x;
        float rightEdge = Camera.main.ViewportToWorldPoint(Vector2.right).x;

        transform.position += m_direction * m_speed * Time.deltaTime;

        foreach (Transform enemy in transform)
        {
            if (!enemy.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (m_direction == Vector3.right && enemy.position.x >= rightEdge - 1)
            {
                AdvanceRow();
                enemy.GetComponent<Enemy>().Attack(SelectRandomWeapon());
            }
            else if (m_direction == Vector3.left && enemy.position.x <= leftEdge + 1)
            {
                AdvanceRow();
                enemy.GetComponent<Enemy>().Attack(SelectRandomWeapon());
            }

        }
    }

    private GameObject SelectRandomWeapon()
    {
        return m_projectiles[Random.Range(0, m_projectiles.Length)];
    }

    private void AdvanceRow()
    {
        m_direction = -m_direction;
        transform.position += Vector3.down;
    }

    public void RemoveEnemy()
    {
        EnemyCount--;
    }
}
