using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject Player { get; private set; }

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    public void GameOver()
    {
        Player = null;
    }
}
