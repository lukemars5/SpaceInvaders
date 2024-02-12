using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float m_speed;

    public virtual void Update()
    {
        transform.position += transform.up * m_speed * Time.deltaTime;

        if (CheckIsOnScreen())
        {
            Destroy(gameObject);
        }
    }

    private bool CheckIsOnScreen()
    {
        Vector2 position = Camera.main.WorldToScreenPoint(transform.position);

        if (position.y <= 0 || position.y >= Screen.width)
        {
            return true;
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !gameObject.CompareTag("PlayerProjectile"))
        {
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Enemy") && gameObject.CompareTag("PlayerProjectile"))
        {
            Destroy(gameObject);
        }
        else
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
