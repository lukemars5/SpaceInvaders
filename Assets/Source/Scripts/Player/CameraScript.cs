using UnityEngine;

public class CameraScript : MonoBehaviour
{
    private float m_defaultZoom;

    private bool m_isFocused;

    private readonly Vector3 m_offset = new Vector3(0, 0, -10f);
    private Vector3 m_defaultPosition;

    private Camera m_camera;

    void Start()
    {
        m_camera = Camera.main;
        m_defaultZoom = m_camera.orthographicSize;
        m_defaultPosition = m_camera.transform.position;
    }

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0) && !m_isFocused)
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("CelestialBody"))
            {
                m_camera.orthographicSize = hit.transform.lossyScale.x;
                m_camera.transform.position = hit.transform.position + m_offset;
                m_isFocused = true;
            }
            else
            {
                Debug.Log("No celestial body found");
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape) && m_isFocused)
        {
            m_camera.orthographicSize = m_defaultZoom;
            m_camera.transform.position = m_defaultPosition;
            m_isFocused = false;
        }
    }
}
