using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public int EnemyCount { get; private set; }
    private int m_amountKilled = 0;
    private int m_baseEnemyAmount;
    private const int k_rows = 6;
    private const int k_columns = 15;

    private float m_difficultyMultiplier;
    private float m_percentKilled = 0;
    private const float k_spawnSpacing = 2f;

    private bool m_gameOverCalled = false;

    private GameManager m_gameManager;
    [SerializeField] private Enemy[] m_enemyPrefabs;
    [SerializeField] private GameObject[] m_projectiles;
    [SerializeField] private AnimationCurve m_speed;
    [SerializeField] private AnimationCurve m_firingDelay;

    private Vector3 m_direction = Vector3.right;

    [Header("Debug")]
    public bool m_isSpawningEnabled = true;

    private void Awake()
    {
        m_gameManager = GameManager.Instance;
    }

    void Start()
    {
        m_difficultyMultiplier = m_gameManager.DifficultyMultiplier;

        if (m_isSpawningEnabled)
        {
            float width = k_spawnSpacing * k_columns - 1;
            float height = k_spawnSpacing * k_rows - 1;
            Vector2 center = new Vector2(-width / 2, -height / 2);

            for (int row = 0; row < k_rows; row++)
            {
                Vector2 rowPosition = new Vector2(center.x, center.y + row * k_spawnSpacing);

                for (int column = 0; column < k_columns; column++)
                {
                    Enemy enemy = Instantiate(m_enemyPrefabs[row], transform);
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

        m_baseEnemyAmount = EnemyCount;

        Invoke(nameof(TriggerAttack), m_difficultyMultiplier);
    }

    private void Update()
    {
        float bottomEdge = Camera.main.ViewportToWorldPoint(Vector2.zero).x;
        float leftEdge = bottomEdge;
        float rightEdge = Camera.main.ViewportToWorldPoint(Vector2.right).x;

        transform.position += m_direction * m_speed.Evaluate(m_percentKilled) * Time.deltaTime;

        foreach (Transform enemy in transform)
        {
            if (!enemy.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (m_direction == Vector3.right && enemy.position.x >= rightEdge - 1)
            {
                AdvanceRow();
            }
            else if (m_direction == Vector3.left && enemy.position.x <= leftEdge + 1)
            {
                AdvanceRow();
            }

            if (enemy.position.y <= bottomEdge && !m_gameOverCalled)
            {
                m_gameManager.GameOver(false);
                m_gameOverCalled = true;
            }
        }

        if (EnemyCount <= 0 && !m_gameOverCalled)
        {
            m_gameManager.GameOver(true);
            m_gameOverCalled = true;
        }
    }

    private void TriggerAttack()
    {
        Invoke(nameof(TriggerAttack), m_firingDelay.Evaluate(m_percentKilled) * m_difficultyMultiplier);

        foreach (Transform enemy in transform)
        {
            if (!enemy.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (Random.value < (1f / EnemyCount))
            {
                enemy.GetComponent<Enemy>().Attack(SelectRandomWeapon());
                break;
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
        m_amountKilled++;

        m_percentKilled = (float)m_amountKilled / m_baseEnemyAmount;
    }
}
