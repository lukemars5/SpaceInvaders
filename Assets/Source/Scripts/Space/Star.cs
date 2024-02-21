using UnityEngine;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    public int PlanetCount { get; private set; }

    void Start()
    {
        foreach (Transform child in transform)
        {
            PlanetCount++;
        }
    }

    void Update()
    {
        
    }

    private void OnMouseOver()
    {
        
    }

    public void ShowPlanets()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    public void HidePlanets()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
}
