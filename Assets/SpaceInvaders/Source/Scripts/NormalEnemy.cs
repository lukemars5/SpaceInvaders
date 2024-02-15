using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalEnemy : Enemy
{
    [Header("Animation")]
    private int m_currentSprite = 0;
    private float m_animationSpeed = 1.5f;
    [SerializeField] private Sprite[] m_sprites;
    private SpriteRenderer m_spriteRenderer;

    protected override void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        base.Awake();
    }

    void Start()
    {
        InvokeRepeating(nameof(Animate), m_animationSpeed, m_animationSpeed);
    }

    private void Animate()
    {
        m_currentSprite = (m_currentSprite + 1) % m_sprites.Length;
        m_spriteRenderer.sprite = m_sprites[m_currentSprite];
    }

    protected override void OnDestroy()
    {
        CancelInvoke(nameof(Animate));
        base.OnDestroy();
    }
}
