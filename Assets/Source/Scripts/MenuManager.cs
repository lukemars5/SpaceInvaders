using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button m_playButton;
    [SerializeField] private Button m_optionsButton;
    [SerializeField] private Button m_quitButton;

    private void Awake()
    {
        m_playButton.onClick.AddListener(Play);
        m_optionsButton.onClick.AddListener(Options);
        m_quitButton.onClick.AddListener(Quit);
    }

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (GameManager.Instance)
        {
            Destroy(GameManager.Instance.gameObject);
        }
    }

    public void Play()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);      // Worldmap scene index
    }

    public void Options()
    {
        // Open options menu
    }

    public void Quit()
    {
        Application.Quit();
    }
}
