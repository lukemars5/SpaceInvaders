using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public float MaxHealth;
    public float Health { get; private set; }

    void Awake()
    {
        Health = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
    }
}
