using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceManager : MonoBehaviour
{
    private GameObject unlockScreen;
    private TMP_Text livesText;
    private Button lifeButton;
    private Button weaponButton;

    private GameManager m_gameManager;

    void Awake()
    {
        if (FindObjectOfType<GameManager>() != null)
        {
            m_gameManager = FindObjectOfType<GameManager>();
        }
        else
        {
            m_gameManager = new GameObject().AddComponent<GameManager>();
            m_gameManager.name = m_gameManager.GetType().ToString();
            m_gameManager.GetComponent<GameManager>().enabled = true;
        }

        unlockScreen = GameObject.Find("UnlockScreen");
        livesText = GameObject.Find("LivesText").GetComponent<TMP_Text>();
        lifeButton = GameObject.Find("AddLifeButton").GetComponent<Button>();
        weaponButton = GameObject.Find("AddWeaponButton").GetComponent<Button>();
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
