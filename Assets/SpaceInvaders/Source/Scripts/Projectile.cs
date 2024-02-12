using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float m_speed;

    void Update()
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
}
