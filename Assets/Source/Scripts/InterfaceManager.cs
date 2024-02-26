using System.Linq;
using TMPro;
using UnityEngine;

public class InterfaceManager : MonoBehaviour
{
    [SerializeField] private GameObject unlockScreen;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text nameText;

    private GameManager m_gameManager;

    void Awake()
    {
        m_gameManager = GameManager.Instance;
    }

    private void Start()
    {
        gameOverScreen.SetActive(false);

        if (m_gameManager.DidPlayerWin)
        {
            unlockScreen.SetActive(true);
        }
        else
        {
            unlockScreen.SetActive(false);

            if (m_gameManager.Lives <= 0)
            {
                gameOverScreen.SetActive(true);

                PlayerPrefs.DeleteAll();
                m_gameManager.Lives = 1;

                m_gameManager.SavePlayerStats();
            }
        }
    }

    private void Update()
    {
        livesText.text = "Lives: " + m_gameManager.Lives;

        DetectBody();
    }

    private void DetectBody()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

        if (hit.collider != null && hit.collider.GetComponent<Star>())
        {
            Star star = hit.collider.GetComponent<Star>();

            nameText.text = star.name + " - " + star.transform.childCount + " Planets";
            nameText.color = GetDifficultyColour(star.AverageDifficulty);
        }
        else if (hit.collider != null && hit.collider.GetComponent<Planet>())
        {
            Planet planet = hit.collider.GetComponent<Planet>();

            nameText.text = planet.name;
            nameText.color = GetDifficultyColour(planet.DifficultyMultiplier);
        }
        else
        {
            nameText.text = "";
            nameText.color = Color.white;
        }
    }

    private Color GetDifficultyColour(float difficulty)
    {
        var gradient = new Gradient();

        var colours = new GradientColorKey[3];
        colours[0] = new GradientColorKey(Color.red, 0.25f);
        colours[1] = new GradientColorKey(Color.yellow, 0.625f);
        colours[2] = new GradientColorKey(Color.green, 1f);

        gradient.SetKeys(colours, gradient.alphaKeys);

        return gradient.Evaluate(difficulty);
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

        m_gameManager.SavePlayerWeapons();

        unlockScreen.SetActive(false);
    }
}
