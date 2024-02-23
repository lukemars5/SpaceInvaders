using UnityEngine;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    public int PlanetCount { get; private set; }

    private float m_overallDifficulty = 0;

    private Transform[] m_planets;

    void Awake()
    {
        m_planets = new Transform[transform.childCount];

        for (int i = 0; i < m_planets.Length; i++)
        {
            m_planets[i] = transform.GetChild(i);
            m_planets[i].gameObject.SetActive(false);
            m_overallDifficulty += m_planets[i].GetComponent<Planet>().DifficultyMultiplier;
        }

        m_overallDifficulty /= transform.childCount;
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
