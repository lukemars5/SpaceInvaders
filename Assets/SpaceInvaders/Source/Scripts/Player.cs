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
    public Weapon CurrentWeapon { get; private set; }
    [SerializeField] private Weapon[] m_weapons;

    [SerializeField] private KeyCode m_fire = KeyCode.Space;

    void Awake()
    {
        m_muzzle = transform.Find("MuzzlePosition");
        CurrentWeapon = m_weapons[0];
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

        switch (CurrentWeapon.fireMode)
        {
            case Weapon.FireMode.Semi:
                if (Input.GetKeyDown(m_fire) && m_canFire)
                {
                    CurrentWeapon.Fire(m_muzzle.position);
                    m_canFire = false;

                    Invoke(nameof(ResetCanFire), CurrentWeapon.FireRate);
                }
                break;
            case Weapon.FireMode.Automatic:
                if (Input.GetKey(m_fire) && m_canFire)
                {
                    CurrentWeapon.Fire(m_muzzle.position);
                    m_canFire = false;

                    Invoke(nameof(ResetCanFire), CurrentWeapon.FireRate);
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
            CurrentWeapon = m_weapons[0];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            CurrentWeapon = m_weapons[1];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            CurrentWeapon = m_weapons[2];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            CurrentWeapon = m_weapons[3];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            CurrentWeapon = m_weapons[4];
        }
        else if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            CurrentWeapon = m_weapons[5];
        }
    }

    void OnDestroy()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();

        gameManager.GameOver();
    }
}
