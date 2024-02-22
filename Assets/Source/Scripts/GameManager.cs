using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    private int m_lives;

    public float DifficultyMultiplier { get; private set; }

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

                DifficultyMultiplier = 1;
                Player = null;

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
        if (didWin)
        {
            // Unlock new weapon or gain new life
            m_lives++;
        }
        else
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
}
