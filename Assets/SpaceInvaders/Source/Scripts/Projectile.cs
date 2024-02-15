using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float m_speed;

    protected Vector3 m_direction;

    private Weapon m_firedWeapon;

    protected virtual void Awake()
    {
        if (gameObject.CompareTag("PlayerProjectile"))
        {
            m_firedWeapon = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>().CurrentWeapon;
            m_direction = transform.up;
        }
        else
        {
            m_firedWeapon = null;
            m_direction = Vector3.down;
        }
    }

    protected virtual void Update()
    {
        transform.position += m_direction * m_speed * Time.deltaTime;

        if (CheckIsOnScreen())
        {
            Destroy(gameObject);
        }
    }

    protected bool CheckIsOnScreen()
    {
        Vector2 position = Camera.main.WorldToScreenPoint(transform.position);

        if (position.y <= 0 || position.y >= Screen.width)
        {
            return true;
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameObject.CompareTag("EnemyProjectile"))
        {
            //collision.GetComponent<HealthComponent>().TakeDamage(25);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Enemy") && gameObject.CompareTag("PlayerProjectile"))
        {
            if (m_firedWeapon.DamageRadius > 0)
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
            }
            else
            {
                collision.GetComponent<HealthComponent>().TakeDamage(m_firedWeapon.Damage);
            }

            Destroy(gameObject);
        }
    }

    private float CalculateSplashDamage(Collider2D collider)
    {
        return m_firedWeapon.Damage * (1 / Mathf.Sqrt((transform.position - collider.transform.position).magnitude));
    }
}
