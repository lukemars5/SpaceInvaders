using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraScript : MonoBehaviour
{
    private float m_defaultZoom;

    private FocusMode m_focusMode;

    private readonly Vector3 m_offset = new Vector3(0, 0, -10f);
    private Vector3 m_defaultPosition;

    private Camera m_camera;
    private Star[] m_stars;
    private GameManager m_gameManager;

    public enum FocusMode
    {
        WORLD,
        STAR,
        PLANET
    }

    private void Awake()
    {
        m_stars = FindObjectsOfType<Star>();

        if (FindObjectOfType<GameManager>() != null)
        {
            m_gameManager = FindObjectOfType<GameManager>();
        }
        else
        {
            GameObject newGameManager = new GameObject();
            newGameManager.name = "GameManager";
            m_gameManager = newGameManager.AddComponent<GameManager>();
        }
    }

    void Start()
    {
        m_camera = Camera.main;
        m_defaultZoom = m_camera.orthographicSize;
        m_defaultPosition = m_camera.transform.position;
        m_focusMode = FocusMode.WORLD;
    }

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.collider != null && m_focusMode == FocusMode.WORLD && hit.collider.CompareTag("Star"))
            {
                ZoomToBody(hit.collider.gameObject, true);
            }
            else if (hit.collider != null && m_focusMode == FocusMode.STAR && hit.collider.CompareTag("Planet"))
            {
                ZoomToBody(hit.collider.gameObject, false);
            }
            else if (hit.collider != null && m_focusMode == FocusMode.PLANET && hit.collider.CompareTag("Planet"))
            {
                m_gameManager.UpdateDifficultyMultiplier(hit.collider.GetComponent<Planet>().difficultyMulitplier);
                SceneManager.LoadScene(1);
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ResetCamera();
        }
    }

    private void ZoomToBody(GameObject body, bool isStar)
    {
        if (isStar)
        {
            m_camera.orthographicSize = body.transform.lossyScale.x * 3f;
            m_camera.transform.position = body.transform.position + m_offset;

            body.GetComponent<Star>().ShowPlanets();
            m_focusMode = FocusMode.STAR;
        }
        else
        {
            m_camera.orthographicSize = body.transform.lossyScale.x;
            m_camera.transform.position = body.transform.position + m_offset;

            m_focusMode = FocusMode.PLANET;
        }
    }

    public void ResetCamera()
    {
        m_camera.orthographicSize = m_defaultZoom;
        m_camera.transform.position = m_defaultPosition;

        for (int i = 0; i < m_stars.Length; i++)
        {
            m_stars[i].HidePlanets();
        }

        m_focusMode = FocusMode.WORLD;
    }
}
