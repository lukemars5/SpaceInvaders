using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFreeroam : MonoBehaviour
{
    [SerializeField] private float m_moveSpeed = 5f;

    private Vector2 m_direction;

    private Rigidbody2D m_rigidbody2D;

    void Start()
    {
        m_rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        m_rigidbody2D.AddForce(m_direction * m_moveSpeed);
    }

    void HandleInput()
    {
        m_direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        m_direction.Normalize();
    }
}
