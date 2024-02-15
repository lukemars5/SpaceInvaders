using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : Enemy
{
    public float Speed { get; private set; }
    [SerializeField] private float m_speed;
}
