using UnityEngine;
using UnityEngine.InputSystem;

namespace LaserHit2D
{
    public class MirrorRotator : MonoBehaviour
    {
        [SerializeField] private float m_RotationAngle = 45f;
        [SerializeField] private string m_CameraName = "Main Camera";
        private Camera m_GameplayCamera;

        private void Awake()
        {
            m_GameplayCamera = GameObject.Find(m_CameraName)?.GetComponent<Camera>();

            if (m_GameplayCamera == null)
            {
                foreach (Camera cam in Camera.allCameras)
                {
                    if (cam.tag != "MainCamera")
                    {
                        m_GameplayCamera = cam;
                        break;
                    }
                }
            }
        }

        private void Update()
        {
            if (m_GameplayCamera == null) return;

            HandleMouseInput();
            HandleTouchInput();
        }

        private void HandleMouseInput()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                Vector3 screenPos = mouse.position.ReadValue();
                screenPos.z = Mathf.Abs(m_GameplayCamera.transform.position.z - transform.position.z);
                Vector2 worldPos = m_GameplayCamera.ScreenToWorldPoint(screenPos);
                Collider2D hit = Physics2D.OverlapPoint(worldPos);

                if (hit != null && hit.gameObject == gameObject)
                {
                    RotateMirror();
                }
            }
        }

        private void HandleTouchInput()
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen == null) return;

            var primaryTouch = touchscreen.primaryTouch;
            if (primaryTouch.press.wasPressedThisFrame)
            {
                Vector3 screenPos = primaryTouch.position.ReadValue();
                screenPos.z = Mathf.Abs(m_GameplayCamera.transform.position.z - transform.position.z);
                Vector2 worldPos = m_GameplayCamera.ScreenToWorldPoint(screenPos);
                Collider2D hit = Physics2D.OverlapPoint(worldPos);

                if (hit != null && hit.gameObject == gameObject)
                {
                    RotateMirror();
                }
            }
        }

        public void RotateMirror()
        {
            transform.Rotate(0f, 0f, m_RotationAngle);
        }
    }
}