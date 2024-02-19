using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attractor : MonoBehaviour
{
    [HideInInspector] public float mass;
    private const float k_gravityConstant = 667.4f;

    public Vector2 m_initialVelocity;

    private Rigidbody2D m_rb2D;
    private Attractor[] m_attractors;

    void Awake()
    {
        m_rb2D = GetComponent<Rigidbody2D>();
        m_attractors = FindObjectsOfType<Attractor>();
        mass = m_rb2D.mass;
    }

    private void Start()
    {
        m_rb2D.AddForce(m_initialVelocity);
    }

    void FixedUpdate()
    {
        foreach (Attractor attractor in m_attractors)
        {
            if (attractor != this)
            {
                Attract(attractor);
            }
        }
    }

    void Attract(Attractor attractor)
    {
        Rigidbody2D attractorRb = attractor.m_rb2D;

        Vector2 previousPosition = attractorRb.position;

        Vector2 direction = m_rb2D.position - attractorRb.position;
        float distance = direction.sqrMagnitude;

        float forceMagnitude = k_gravityConstant * (m_rb2D.mass * attractorRb.mass) / distance;
        Vector2 force = direction.normalized * forceMagnitude;

        attractorRb.AddForce(force);
    }
}
