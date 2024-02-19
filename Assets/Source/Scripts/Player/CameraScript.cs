using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    private float m_cameraZoomSensitivity = 3f;
    private float m_cameraZoomResetSpeed = 120f;

    public bool m_isZooming;

    private Vector2 m_cameraZoomLimit = new Vector2(15f, 1000f);

    private Camera m_camera;
    private PlayerFreeroam m_player;

    void Start()
    {
        m_camera = Camera.main;
        m_player = FindObjectOfType<PlayerFreeroam>();
    }

    void Update()
    {
        HandleInput();

        transform.position = m_player.transform.position;
        transform.position += Vector3.back * 10;
    }

    private void HandleInput()
    {
        if (Input.mouseScrollDelta != Vector2.zero)
        {
            m_camera.orthographicSize -= Input.mouseScrollDelta.y * m_cameraZoomSensitivity;
            m_camera.orthographicSize = Mathf.Clamp(m_camera.orthographicSize, m_cameraZoomLimit.x, m_cameraZoomLimit.y);
        }

        if (Input.GetKeyDown(KeyCode.F) && !m_isZooming)
        {
            m_isZooming = true;
        }
        if (m_isZooming)
        {
            ResetCameraZoom();
        }
    }

    private void ResetCameraZoom()
    {
        if (m_camera.orthographicSize > m_cameraZoomLimit.x)
        {
            m_camera.orthographicSize -= m_cameraZoomResetSpeed * Time.deltaTime;
        }
        else
        {
            m_isZooming = false;
            m_camera.orthographicSize = m_cameraZoomLimit.x;
        }
    }
}
