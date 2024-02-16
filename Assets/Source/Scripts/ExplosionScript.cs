using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    private int m_currentFrame = 0;
    [SerializeField] private float m_animationSpeed;
    [SerializeField] private Sprite[] m_frames;
    private SpriteRenderer m_spriteRenderer;

    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(Animate), m_animationSpeed, m_animationSpeed);
        Destroy(gameObject, m_animationSpeed * m_frames.Length);
    }

    private void Animate()
    {
        m_currentFrame = (m_currentFrame + 1) % m_frames.Length;
        m_spriteRenderer.sprite = m_frames[m_currentFrame];
    }
}
