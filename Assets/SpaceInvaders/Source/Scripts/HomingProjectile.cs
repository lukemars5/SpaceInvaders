using System.Linq;
using UnityEngine;

public class HomingProjectile : Projectile
{
    private const int k_baseSpeed = 10;
    private const int k_noTargetSpeed = 30;
    private const int k_slowSpeed = 5;
    private const int k_fuseTimer = 10;

    private float m_lerpSpeed = 5;
    [SerializeField] private float m_rotateSpeed;

    private Transform m_target;
    private EnemyManager m_enemyManager;
    private GameManager m_gameManager;

    protected override void Awake()
    {
        m_enemyManager = FindObjectOfType<EnemyManager>();
        m_gameManager = FindObjectOfType<GameManager>();

        base.Awake();
    }

    private void Start()
    {
        m_speed = k_baseSpeed;

        if (gameObject.CompareTag("PlayerProjectile")/* && m_enemyManager.EnemyCount > 0*/)
        {
            m_target = FindClosestEnemy(GameObject.FindGameObjectsWithTag("Enemy").Select(enemy => enemy.transform).ToArray());
        }
        else if (gameObject.CompareTag("EnemyProjectile") && m_gameManager.Player != null)
        {
            m_target = GameObject.FindGameObjectWithTag("Player").transform;
        }

        Destroy(gameObject, k_fuseTimer);
    }

    protected override void Update()
    {
        RotateToTarget();

        transform.position += transform.up * m_speed * Time.deltaTime;

        if (CheckIsOnScreen())
        {
            Destroy(gameObject);
        }
    }

    private void RotateToTarget()
    {
        if (m_target != null)
        {
            Vector3 direction = m_target.position - transform.position;
            direction.Normalize();

            float rotateAmount = Vector3.Cross(transform.up, direction).z;
            Mathf.Clamp(rotateAmount, -0.75f, 0.75f);

            Debug.Log(rotateAmount);

            float blend = Mathf.Pow(0.5f, m_lerpSpeed * Time.deltaTime);
            if (rotateAmount > 0.25f || rotateAmount < -0.25f)
            {
                m_speed = Mathf.Lerp(k_slowSpeed, m_speed, blend);
            }
            else
            {
                m_speed = Mathf.Lerp(k_baseSpeed, m_speed, blend);
            }

            transform.Rotate(Vector3.forward * rotateAmount * m_rotateSpeed * Time.deltaTime);
        }
        else if (m_target == null && gameObject.CompareTag("PlayerProjectile") && m_enemyManager.EnemyCount > 0)
        {
            m_target = FindClosestEnemy(GameObject.FindGameObjectsWithTag("Enemy").Select(enemy => enemy.transform).ToArray());
        }
        else
        {
            m_speed = k_noTargetSpeed;
        }
    }

    private Transform FindClosestEnemy(Transform[] enemies)
    {
        Transform closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Transform enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }
}
