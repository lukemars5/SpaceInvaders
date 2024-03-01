using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected float m_speed;

    protected Vector3 m_direction;

    private Weapon m_firedWeapon;

    protected ProjectileOwner m_owner;

    [Header("Explosion")]
    [Tooltip("Only used for explosive weapons")]
    [SerializeField] private GameObject m_explosionPrefab;
    [SerializeField] private float m_explosionScale = 1;

    public enum ProjectileOwner
    {
        Player,
        Enemy
    }

    protected virtual void Awake()
    {
        if (gameObject.CompareTag("PlayerProjectile"))
        {
            m_owner = ProjectileOwner.Player;
            m_firedWeapon = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>().CurrentWeapon;
            m_direction = transform.up;
        }
        else if (gameObject.CompareTag("EnemyProjectile"))
        {
            m_owner = ProjectileOwner.Enemy;
            m_firedWeapon = null;
            m_direction = Vector3.down;
        }
    }

    protected virtual void Update()
    {
        transform.position += m_direction * m_speed * Time.deltaTime;

        if (IsOffScreen())
        {
            if (m_owner == ProjectileOwner.Player && m_firedWeapon.IsExplosive)
            {
                Explode();
            }

            Destroy(gameObject);
        }
    }

    protected bool IsOffScreen()
    {
        Vector2 position = Camera.main.WorldToScreenPoint(transform.position);

        if (position.y <= -125 || position.y >= Screen.height * 1.25f)
        {
            return true;
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && m_owner == ProjectileOwner.Player)
        {
            if (m_firedWeapon.IsExplosive)
            {
                Explode();
            }
            else
            {
                collision.GetComponent<HealthComponent>().TakeDamage(m_firedWeapon.Damage);
            }

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Player") && m_owner == ProjectileOwner.Enemy)
        {
            collision.GetComponent<HealthComponent>().TakeDamage(100);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Bunker"))
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<HealthComponent>().TakeDamage(50);
            collision.gameObject.GetComponent<Bunker>().UpdateColour();
        }
        else if (gameObject.CompareTag("PlayerProjectile") && collision.CompareTag("EnemyProjectile"))
        {
            if (m_firedWeapon && m_firedWeapon.IsExplosive)
            {
                Explode();
            }

            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }

    private float CalculateSplashDamage(Collider2D collider)
    {
        return m_firedWeapon.Damage * (1 / Mathf.Sqrt((transform.position - collider.transform.position).magnitude));
    }

    protected void Explode()
    {
        List<Collider2D> colliders = new List<Collider2D>();

        if (Physics2D.OverlapCircle(transform.position, m_firedWeapon.DamageRadius, new ContactFilter2D().NoFilter(), colliders) > 0)
        {
            foreach (Collider2D collider in colliders)
            {
                if (collider.CompareTag("Enemy"))
                {
                    collider.GetComponent<HealthComponent>().TakeDamage(CalculateSplashDamage(collider));
                }
            }
        }

        GameObject explosion = Instantiate(m_explosionPrefab, transform.position, Quaternion.Euler(0f, 0f, Random.Range(0, 360)));
        explosion.transform.localScale *= m_explosionScale;
    }
}
