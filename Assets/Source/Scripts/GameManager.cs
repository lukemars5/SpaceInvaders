using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject Player { get; private set; }

    public GameMode m_gameMode;

    public enum GameMode
    {
        FREEROAM,
        INVASION
    };

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");

        UpdateGameMode(SceneManager.GetActiveScene().buildIndex);

        DontDestroyOnLoad(gameObject);
    }

    private void OnLevelWasLoaded(int level)
    {
        UpdateGameMode(level);
    }

    public void UpdateGameMode(int gameModeIndex)
    {
        if (gameModeIndex == 0)
        {
            m_gameMode = GameMode.FREEROAM;
        }
        else if (gameModeIndex >= 1)
        {
            m_gameMode = GameMode.INVASION;
        }
        else
        {
            Debug.Log("Error: Invalid game mode index");
        }
    }
}
