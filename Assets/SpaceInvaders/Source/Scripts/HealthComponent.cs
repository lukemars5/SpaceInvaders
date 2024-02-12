using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private float m_maxHealth;
    private float m_health;

    void Start()
    {
        m_health = m_maxHealth;
    }

    public void TakeDamage(float damage)
    {
        m_health -= damage;

        if (m_health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
