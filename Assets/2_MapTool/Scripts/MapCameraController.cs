using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MapTool
{
    /// <summary>
    /// Handles camera movement (pan and zoom) for the map editor.
    /// Should be attached to the Main Camera in the MapTool scene.
    /// </summary>
    public class MapCameraController : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float zoomSpeed = 5f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 50f;

        private Camera _mainCamera;
        private Vector3 _lastPanPosition;
        
        private void Awake()
        {
            _mainCamera = GetComponent<Camera>();
        }

        void Update()
        {
            if (IsPointerOverUI())
            {
                return;
            }

            HandlePan();
            HandleZoom();
        }

        private void HandlePan()
        {
            if (Input.GetMouseButtonDown(2)) // Middle mouse button
            {
                _lastPanPosition = Input.mousePosition;
            }

            if (Input.GetMouseButton(2))
            {
                Vector3 delta = Input.mousePosition - _lastPanPosition;
                transform.Translate(-delta.x * panSpeed * Time.deltaTime, -delta.y * panSpeed * Time.deltaTime, 0);
                _lastPanPosition = Input.mousePosition;
            }
        }

        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                float newSize = _mainCamera.orthographicSize - scroll * zoomSpeed;
                _mainCamera.orthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
            }
        }

        private static readonly List<RaycastResult> s_raycastResults = new List<RaycastResult>();

        private static bool IsPointerOverUI()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            PointerEventData pointerData = new PointerEventData(eventSystem) { position = Input.mousePosition };
            s_raycastResults.Clear();
            eventSystem.RaycastAll(pointerData, s_raycastResults);

            for (int i = 0; i < s_raycastResults.Count; i++)
            {
                if (s_raycastResults[i].gameObject.GetComponent<Graphic>() != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
