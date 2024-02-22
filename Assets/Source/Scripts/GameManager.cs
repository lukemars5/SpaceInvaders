using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float DifficultyMultiplier { get; private set; }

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
        }
        else
        {
            // Decrease player lives
        }

        StartCoroutine(LoadNewScene(0));
    }

    IEnumerator LoadNewScene(int level)
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(level);
    }
}
