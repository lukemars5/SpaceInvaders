using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Animation")]
    private int m_currentSprite = 0;
    [SerializeField] private float m_animationSpeed = 1.5f;
    [SerializeField] private Sprite[] m_sprites;
    private SpriteRenderer m_spriteRenderer;

    private EnemyManager m_enemyManager;

    void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_enemyManager = FindObjectOfType<EnemyManager>();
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

    public void Attack(GameObject weapon)
    {
        Instantiate(weapon, gameObject.transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        m_enemyManager.RemoveEnemy();
        CancelInvoke(nameof(Animate));
    }
}
