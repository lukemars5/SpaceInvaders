using System.Collections;
using UnityEngine;

public class BossEnemy : Enemy
{
    public float Speed { get; private set; }
    [SerializeField] private float m_speed;
    [SerializeField] private float m_firingDelay;

    private Vector2 m_screenLimits;
    private Vector3 m_direction = Vector3.right;

    private GameManager m_gameManager;
    [SerializeField] private GameObject m_weapon;

    protected override void Awake()
    {
        m_screenLimits = new Vector2(Camera.main.ViewportToWorldPoint(Vector2.zero).x, Camera.main.ViewportToWorldPoint(Vector2.right).x);
        m_gameManager = GameManager.Instance;

        StartCoroutine(Attack());

        base.Awake();
    }

    protected override void Update()
    {
        transform.position += m_direction * m_speed * Time.deltaTime;

        if (m_direction == Vector3.right && transform.position.x >= m_screenLimits.y - 2)
        {
            m_direction = -m_direction;
        }
        else if (m_direction == Vector3.left && transform.position.x <= m_screenLimits.x + 2)
        {
            m_direction = -m_direction;
        }

        base.Update();
    }

    IEnumerator Attack()
    {
        yield return new WaitForSeconds(m_firingDelay * m_gameManager.DifficultyMultiplier);

        Attack(m_weapon);

        StartCoroutine(Attack());
    }
}
