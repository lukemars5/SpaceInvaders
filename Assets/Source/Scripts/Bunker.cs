using UnityEngine;

public class Bunker : MonoBehaviour
{
    private Color m_baseColour;

    private SpriteRenderer m_spriteRenderer;
    private HealthComponent m_healthComponent;

    void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_healthComponent = GetComponent<HealthComponent>();
    }

    private void Start()
    {
        m_baseColour = m_spriteRenderer.color;
    }

    private void Update()
    {
        if (m_healthComponent.Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            m_healthComponent.TakeDamage(100);
            collision.gameObject.GetComponent<HealthComponent>().TakeDamage(5000);
        }

        UpdateColour();
    }

    public void UpdateColour()
    {
        m_spriteRenderer.color = GetHealthColour(m_healthComponent.Health);
    }

    private Color GetHealthColour(float health)
    {
        health /= m_healthComponent.MaxHealth;

        var gradient = new Gradient();

        var colours = new GradientColorKey[2];
        colours[0] = new GradientColorKey(Color.red, 0);
        colours[1] = new GradientColorKey(m_baseColour, 1);

        gradient.SetKeys(colours, gradient.alphaKeys);

        return gradient.Evaluate(health);
    }
}
