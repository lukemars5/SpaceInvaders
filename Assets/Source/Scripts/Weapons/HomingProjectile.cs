using System.Linq;
using UnityEngine;

public class HomingProjectile : Projectile
{
    private const int k_baseSpeed = 10;
    private const int k_noTargetSpeed = 30;
    private const int k_slowSpeed = 5;
    private const int k_fuseTimer = 10;

    [Header("Homing Attributes")]
    [SerializeField] private float m_rotateSpeed;
    private float m_lerpSpeed = 5;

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

        SelectTarget();

        // Missile will explode after its fuse expires
        Destroy(gameObject, k_fuseTimer);
        Invoke(nameof(Destroy), k_fuseTimer);
    }

    protected override void Update()
    {
        RotateToTarget();

        transform.position += transform.up * m_speed * Time.deltaTime;

        if (IsOffScreen())
        {
            if (m_owner == ProjectileOwner.Player)
            {
                Explode();
            }

            Destroy(gameObject);
        }
    }

    private void SelectTarget()
    {
        m_target = null;

        if (m_owner == ProjectileOwner.Player && m_enemyManager.EnemyCount > 0)
        {
            m_target = FindClosestEnemy(GameObject.FindGameObjectsWithTag("Enemy").Select(enemy => enemy.transform).ToArray());
            return;
        }
        else if (m_owner == ProjectileOwner.Enemy && m_gameManager.Player != null)
        {
            m_target = GameObject.FindGameObjectWithTag("Player").transform;
            return;
        }

        m_speed = k_noTargetSpeed;
    }

    private void RotateToTarget()
    {
        SelectTarget();

        if (m_target != null)
        {
            Vector3 direction = m_target.position - transform.position;
            direction.Normalize();

            float rotateAmount = Vector3.Cross(transform.up, direction).z;
            Mathf.Clamp(rotateAmount, -0.75f, 0.75f);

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
