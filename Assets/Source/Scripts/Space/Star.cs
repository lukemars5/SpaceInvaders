using UnityEngine;

public class Star : MonoBehaviour
{
    public int PlanetCount { get; private set; }

    public float AverageDifficulty { get; private set; }

    private Transform[] m_planets;

    void Awake()
    {
        m_planets = new Transform[transform.childCount];

        for (int i = 0; i < m_planets.Length; i++)
        {
            m_planets[i] = transform.GetChild(i);
            m_planets[i].gameObject.SetActive(false);
            AverageDifficulty += m_planets[i].GetComponent<Planet>().DifficultyMultiplier;
        }

        AverageDifficulty /= transform.childCount;

        Debug.Log("Overall difficulty of " + name + " is " + AverageDifficulty);
    }

    public void ShowPlanets()
    {
        for (int i = 0; i < m_planets.Length; i++)
        {
            m_planets[i].gameObject.SetActive(true);
        }
    }

    public void HidePlanets()
    {
        for (int i = 0; i < m_planets.Length; i++)
        {
            m_planets[i].gameObject.SetActive(false);
        }
    }
}
