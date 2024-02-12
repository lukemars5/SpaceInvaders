using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class Player : MonoBehaviour
{
    [SerializeField] private float m_moveSpeed = 5f;

    private bool m_canFire = true;

    private Vector2 m_direction;

    private Transform m_muzzle;

    [SerializeField] private KeyCode m_fire = KeyCode.Space;

    [SerializeField] private Weapon[] m_weapons;
    private Weapon m_currentWeapon;

    void Awake()
    {
        m_muzzle = transform.Find("MuzzlePosition");
        m_currentWeapon = m_weapons[0];
    }

    void Update()
    {
        HandleInput();

        gameObject.transform.Translate(m_direction * m_moveSpeed * Time.deltaTime);
    }

    void HandleInput()
    {
        m_direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        m_direction.Normalize();

        switch (m_currentWeapon.fireMode)
        {
            case Weapon.FireMode.Semi:
                if (Input.GetKeyDown(m_fire) && m_canFire)
                {
                    m_currentWeapon.Fire(m_muzzle.position);
                    m_canFire = false;

                    Invoke(nameof(ResetCanFire), m_currentWeapon.actualFireRate);
                }
                break;
            case Weapon.FireMode.Automatic:
                if (Input.GetKey(m_fire) && m_canFire)
                {
                    m_currentWeapon.Fire(m_muzzle.position);
                    m_canFire = false;

                    Invoke(nameof(ResetCanFire), m_currentWeapon.actualFireRate);
                }
                break;
            default:
                Debug.Log("Error: No fire mode");
                break;
        }

        SwitchWeapon();
    }

    void ResetCanFire()
    {
        m_canFire = true;
    }

    void SwitchWeapon()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            m_currentWeapon = m_weapons[0];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            m_currentWeapon = m_weapons[1];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            m_currentWeapon = m_weapons[2];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            m_currentWeapon = m_weapons[3];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            m_currentWeapon = m_weapons[4];
        }
    }
}
