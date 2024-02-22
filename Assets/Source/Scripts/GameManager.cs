using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private int m_lives;

    public float DifficultyMultiplier { get; private set; }

    private bool m_didPlayerWin = false;

    public List<Weapon> m_unlockedWeaponsKey;
    public List<bool> m_unlockedWeaponsValue;

    public GameObject Player { get; private set; }

    private GameMode m_gameMode;

    public enum GameMode
    {
        SPACEMAP,
        GAMEPLAY
    };

    void Start()
    {
        UpdateGameMode(SceneManager.GetActiveScene().buildIndex);

        DontDestroyOnLoad(gameObject);
    }

    private void OnLevelWasLoaded(int level)
    {
        UpdateGameMode(level);
    }

    public void UpdateGameMode(int gameModeIndex)
    {
        switch (gameModeIndex)
        {
            case 0:
                m_gameMode = GameMode.SPACEMAP;

                GameObject unlockScreen = GameObject.Find("UnlockScreen");
                Button lifeButton = GameObject.Find("AddLifeButton").GetComponent<Button>();
                Button weaponButton = GameObject.Find("AddWeaponButton").GetComponent<Button>();

                lifeButton.onClick.AddListener(AddLife);
                weaponButton.onClick.AddListener(AddWeapon);
                unlockScreen.SetActive(false);

                DifficultyMultiplier = 1;
                Player = null;

                if (m_didPlayerWin)
                {
                    unlockScreen.SetActive(true);
                }

                LoadPlayerStats();
                UpdateUI();

                if (m_lives <= 0)
                {
                    PlayerPrefs.DeleteAll();
                }
                break;
            case 1:
                m_gameMode = GameMode.GAMEPLAY;
                Player = GameObject.FindGameObjectWithTag("Player");
                break;
            default:
                Debug.Log("Error: invalid game mode index");
                break;
        }
    }

    public void UpdateDifficultyMultiplier(float difficulty)
    {
        DifficultyMultiplier = difficulty;
    }

    public void GameOver(bool didWin)
    {
        m_didPlayerWin = didWin;

        if (!m_didPlayerWin)
        {
            m_lives--;
        }

        SavePlayerStats();

        StartCoroutine(LoadNewScene(0));
    }

    IEnumerator LoadNewScene(int level)
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(level);
    }

    private void LoadPlayerStats()
    {
        m_lives = PlayerPrefs.GetInt("Lives", 1);
    }

    private void SavePlayerStats()
    {
        PlayerPrefs.SetInt("Lives", m_lives);
    }

    private void UpdateUI()
    {
        TMP_Text livesText = GameObject.Find("LivesText").GetComponent<TMP_Text>();
        livesText.text = "Lives: " + m_lives;
    }

    public void AddLife()
    {
        m_lives++;

        SavePlayerStats();
        UpdateUI();

        GameObject unlockScreen = GameObject.Find("UnlockScreen");
        unlockScreen.SetActive(false);
    }

    public void AddWeapon()
    {
        for (int i = 0; i < m_unlockedWeaponsKey.Count; i++)
        {
            if (!m_unlockedWeaponsValue[i])
            {
                m_unlockedWeaponsValue[i] = true;
                break;
            }
        }

        SavePlayerStats();
        UpdateUI();

        GameObject unlockScreen = GameObject.Find("UnlockScreen");
        unlockScreen.SetActive(false);
    }
}
