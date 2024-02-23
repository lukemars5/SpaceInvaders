using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceManager : MonoBehaviour
{
    [SerializeField] private GameObject unlockScreen;
    [SerializeField] private TMP_Text livesText;
    private Button lifeButton;
    private Button weaponButton;

    private GameManager m_gameManager;

    void Awake()
    {
        m_gameManager = GameManager.Instance;
    }

    private void Start()
    {
        if (m_gameManager.DidPlayerWin)
        {
            unlockScreen.SetActive(true);
        }
        else
        {
            unlockScreen.SetActive(false);
        }
    }

    private void Update()
    {
        livesText.text = "Lives: " + m_gameManager.Lives;
    }

    public void AddLife()
    {
        m_gameManager.Lives++;

        m_gameManager.SavePlayerStats();

        unlockScreen.SetActive(false);
    }

    public void AddWeapon()
    {
        for (int i = 0; i < m_gameManager.UnlockedWeapons.Count; i++)
        {
            if (!m_gameManager.UnlockedWeapons.ElementAt(i).Value)
            {
                Weapon weapon = m_gameManager.UnlockedWeapons.ElementAt(i).Key;
                m_gameManager.UnlockedWeapons[weapon] = true;
                break;
            }
        }

        m_gameManager.SavePlayerStats();

        unlockScreen.SetActive(false);
    }
}
