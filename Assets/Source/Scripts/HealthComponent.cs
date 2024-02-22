using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private float m_maxHealth;
    public float Health { get; private set; }

    void Awake()
    {
        Health = m_maxHealth;
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
    }
}
