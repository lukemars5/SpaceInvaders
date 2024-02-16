using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Weapon")]
public class Weapon : ScriptableObject
{
    [SerializeField] private string m_name;

    public float Damage { get; private set; }
    public float DamageRadius { get; private set; }
    public float FireRate { get; private set; }
    [SerializeField] private float m_damage;
    [SerializeField] private float m_damageRadius;
    [SerializeField] private float m_fireRate;
    [SerializeField] private float m_projectilesPerShot;
    [SerializeField] private float m_spread;

    public bool IsExplosive { get; private set; }
    [SerializeField] private bool m_isExplosive;

    [SerializeField] private GameObject m_projectile;

    public FireMode fireMode;

    public enum FireMode
    {
        Semi,
        Automatic
    }

    private void OnEnable()
    {
        Damage = m_damage / m_projectilesPerShot;
        DamageRadius = m_damageRadius;
        FireRate = 60 / m_fireRate;
        IsExplosive = m_isExplosive;
    }

    public void Fire(Vector3 spawnPosition)
    {
        for (int i = 0; i < m_projectilesPerShot; i++)
        {
            Quaternion randomCone = Quaternion.Euler(0f, 0f, Random.Range(-m_spread, m_spread));
            Instantiate(m_projectile, spawnPosition, randomCone);
        }
    }
}
