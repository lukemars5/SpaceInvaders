using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (!_instance)
            {
                _instance = new GameObject().AddComponent<GameManager>();
                _instance.name = _instance.GetType().ToString();
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }

    public int Lives = 1;

    public float DifficultyMultiplier { get; private set; }

    public bool DidPlayerWin = false;

    public Dictionary<Weapon, bool> UnlockedWeapons;

    public GameObject Player { get; private set; }

    public enum GameMode
    {
        SPACEMAP,
        GAMEPLAY
    };

    private void Awake()
    {
        LoadPlayerWeapons();

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UpdateGameMode(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnLevelWasLoaded(int level)
    {
        UpdateGameMode(level);
    }

    public void UpdateGameMode(int gameModeIndex)
    {
        switch (gameModeIndex)
        {
            case 1:
                DifficultyMultiplier = 1;
                Player = null;

                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

                LoadPlayerStats();
                LoadPlayerWeapons();
                break;
            case 2:
                Player = GameObject.FindGameObjectWithTag("Player");

                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;
            default:
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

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
        DidPlayerWin = didWin;

        if (!DidPlayerWin)
        {
            Lives--;
        }

        SavePlayerStats();

        StartCoroutine(LoadNewScene(SceneManager.GetActiveScene().buildIndex - 1));
    }

    IEnumerator LoadNewScene(int level)
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(level);
    }

    private void LoadPlayerStats()
    {
        Lives = PlayerPrefs.GetInt("Lives", 1);
    }

    public void SavePlayerStats()
    {
        PlayerPrefs.SetInt("Lives", Lives);
    }

    private void LoadPlayerWeapons()
    {
        Weapon[] weapons = Resources.LoadAll<Weapon>("Weapons/");

        Array.Sort(weapons, delegate (Weapon x, Weapon y) { return x.Id.CompareTo(y.Id); });

        UnlockedWeapons = new Dictionary<Weapon, bool>()
        {
            { weapons[0], true },
            { weapons[1], Convert.ToBoolean(PlayerPrefs.GetInt("ShotgunUnlocked", 0)) },
            { weapons[2], Convert.ToBoolean(PlayerPrefs.GetInt("ClusterRocketUnlocked", 0)) },
            { weapons[3], Convert.ToBoolean(PlayerPrefs.GetInt("AutoLaserUnlocked", 0)) },
            { weapons[4], Convert.ToBoolean(PlayerPrefs.GetInt("MissileUnlocked", 0)) },
            { weapons[5], true },
        };
    }

    public void SavePlayerWeapons()
    {
        PlayerPrefs.SetInt("ShotgunUnlocked", Convert.ToInt16(UnlockedWeapons.ElementAt(1).Value));
        PlayerPrefs.SetInt("ClusterRocketUnlocked", Convert.ToInt16(UnlockedWeapons.ElementAt(2).Value));
        PlayerPrefs.SetInt("AutoLaserUnlocked", Convert.ToInt16(UnlockedWeapons.ElementAt(3).Value));
        PlayerPrefs.SetInt("MissileUnlocked", Convert.ToInt16(UnlockedWeapons.ElementAt(4).Value));
    }
}
