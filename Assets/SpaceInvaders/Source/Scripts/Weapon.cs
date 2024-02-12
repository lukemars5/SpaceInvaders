using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Weapon")]
public class Weapon : ScriptableObject
{
    [SerializeField] private string m_name;

    [SerializeField] private float m_damage;
    [HideInInspector] public float actualDamage;
    [SerializeField] private float m_fireRate;
    [HideInInspector] public float actualFireRate;
    [SerializeField] private float m_projectilesPerShot;
    [SerializeField] private float m_spread;

    [SerializeField] private GameObject m_projectile;

    public FireMode fireMode;

    public enum FireMode
    {
        Semi,
        Automatic
    }

    private void OnEnable()
    {
        actualDamage = m_damage / m_projectilesPerShot;
        actualFireRate = 60 / m_fireRate;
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
