using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float m_moveSpeed = 5f;

    private bool m_canFire = true;

    private Vector2 m_direction;

    private Transform m_muzzle;
    private Transform[] m_muzzlePositions;
    public Weapon CurrentWeapon { get; private set; }

    [Header("Explosion")]
    [Tooltip("Only used for explosive weapons")]
    [SerializeField] private GameObject m_explosionPrefab;
    [SerializeField] private float m_explosionScale = 1;

    private GameManager m_gameManager;
    private HealthComponent m_healthComponent;

    [SerializeField] private KeyCode m_fire = KeyCode.Space;

    void Awake()
    {
        m_healthComponent = GetComponent<HealthComponent>();
        m_gameManager = GameManager.Instance;

        m_muzzlePositions = new Transform[transform.childCount];

        for (int i = 0; i < m_muzzlePositions.Length; i++)
        {
            m_muzzlePositions[i] = transform.GetChild(i).transform;
        }
    }

    private void Start()
    {
        CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(0).Key;
        m_muzzle = m_muzzlePositions[0];
    }

    void Update()
    {
        HandleInput();

        gameObject.transform.Translate(m_direction * m_moveSpeed * Time.deltaTime);

        if (m_healthComponent.Health <= 0)
        {
            GameObject explosion = Instantiate(m_explosionPrefab, transform.position, Quaternion.Euler(0f, 0f, Random.Range(0, 360)));
            explosion.transform.localScale *= m_explosionScale;

            m_gameManager.GameOver(false);

            Destroy(gameObject);
        }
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

        if (m_muzzle == m_muzzlePositions[0])
        {
            m_muzzle = m_muzzlePositions[1];
        }
        else if (m_muzzle == m_muzzlePositions[1])
        {
            m_muzzle = m_muzzlePositions[0];
        }
    }

    void SwitchWeapon()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && m_gameManager.UnlockedWeapons.ElementAt(0).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(0).Key;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && m_gameManager.UnlockedWeapons.ElementAt(1).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(1).Key;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && m_gameManager.UnlockedWeapons.ElementAt(2).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(2).Key;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) && m_gameManager.UnlockedWeapons.ElementAt(3).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(3).Key;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5) && m_gameManager.UnlockedWeapons.ElementAt(4).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(4).Key;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha9) && m_gameManager.UnlockedWeapons.ElementAt(5).Value)
        {
            CurrentWeapon = m_gameManager.UnlockedWeapons.ElementAt(5).Key;
        }
    }
}
