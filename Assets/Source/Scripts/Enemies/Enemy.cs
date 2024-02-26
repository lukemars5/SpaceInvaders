using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Explosion")]
    [Tooltip("Only used for explosive weapons")]
    [SerializeField] private GameObject m_explosionPrefab;
    [SerializeField] private float m_explosionScale = 1;

    private EnemyManager m_enemyManager;
    private HealthComponent m_healthComponent;

    protected virtual void Awake()
    {
        m_enemyManager = FindObjectOfType<EnemyManager>();
        m_healthComponent = GetComponent<HealthComponent>();
    }

    protected virtual void Update()
    {
        if (m_healthComponent.Health <= 0)
        {
            GameObject explosion = Instantiate(m_explosionPrefab, transform.position, Quaternion.Euler(0f, 0f, Random.Range(0, 360)));
            explosion.transform.localScale *= m_explosionScale;

            m_enemyManager.RemoveEnemy();

            Destroy(gameObject);
        }
    }

    public void Attack(GameObject weapon)
    {
        Instantiate(weapon, gameObject.transform.position, Quaternion.identity);
    }
}
