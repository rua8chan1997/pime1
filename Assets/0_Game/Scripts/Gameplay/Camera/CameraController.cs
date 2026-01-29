namespace Game.Gameplay.Camera
{
    using Falcon.Helpers.Singleton;
    using UnityEngine;

    public class CameraController : Singleton<CameraController>
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float  offset;

        private float Offset => _mainCamera.aspect < 1 ? offset * _mainCamera.aspect / (9f / 16) : offset;
        
        private void Reset()
        {
            _mainCamera = GetComponent<Camera>();
        }

        public Camera MainCamera => _mainCamera;

        public void SetCameraSize(float mapSizeX, float mapSizeY)
        {
            float aspect = 0.65f;
            
            float heightCheck = mapSizeY / aspect / 2;
            float widthCheck = mapSizeX / _mainCamera.aspect / 2;
            float scale = Mathf.Max(heightCheck, widthCheck);
            _mainCamera.orthographicSize = scale;

            Vector3 position = new Vector3(0, 0.5f, 0);
            position.z = _mainCamera.transform.position.z;
            _mainCamera.transform.position = position;
        }

        public void SetCameraSize(float mapSizeX, float mapSizeY, RectTransform gameplayAreaRect)
        {
            if (gameplayAreaRect == null)
            {
                SetCameraSize(mapSizeX, mapSizeY);
                return;
            }

            Camera uiCamera = GetUICamera();
            if (uiCamera == null)
            {
                SetCameraSize(mapSizeX, mapSizeY);
                return;
            }

            Rect gameplayRect = GetScreenRect(gameplayAreaRect, uiCamera);
            float gameplayHeight = gameplayRect.height;
            float gameplayWidth = gameplayRect.width;
            
            float screenHeight = Screen.height;
            float screenWidth = Screen.width;
            
            float heightRatio = gameplayHeight / screenHeight;
            float widthRatio = gameplayWidth / screenWidth;
            
            float heightCheck = mapSizeY / (heightRatio * 2f);
            float widthCheck = mapSizeX / (_mainCamera.aspect * widthRatio * 2f);
            float scale = Mathf.Max(heightCheck, widthCheck);
            _mainCamera.orthographicSize = scale;

            float savedZ = _mainCamera.transform.position.z;
            Vector3 worldCenter = GetWorldCenter(gameplayAreaRect, uiCamera);
            Vector3 position = new Vector3(worldCenter.x, worldCenter.y + Offset, savedZ);
            _mainCamera.transform.position = position;
        }

        public void SetCameraSize(float mapSizeX, float mapSizeY, Vector2 startPosition, Vector2 endPosition)
        {
            Camera uiCamera = GetUICamera();
            if (uiCamera == null)
            {
                SetCameraSize(mapSizeX, mapSizeY);
                return;
            }

            float gameplayHeight = Mathf.Abs(endPosition.y - startPosition.y);
            float gameplayWidth = Mathf.Abs(endPosition.x - startPosition.x);
            
            float screenHeight = Screen.height;
            float screenWidth = Screen.width;
            
            float heightRatio = gameplayHeight / screenHeight;
            float widthRatio = gameplayWidth / screenWidth;
            
            float heightCheck = mapSizeY / (heightRatio * 2f);
            float widthCheck = mapSizeX / (_mainCamera.aspect * widthRatio * 2f);
            float scale = Mathf.Max(heightCheck, widthCheck);
            _mainCamera.orthographicSize = scale;

            Vector2 centerScreen = (startPosition + endPosition) * 0.5f;
            
            Vector3 savedPosition = _mainCamera.transform.position;
            _mainCamera.transform.position = new Vector3(0, 0, savedPosition.z);
            Vector3 worldCenter = _mainCamera.ScreenToWorldPoint(new Vector3(centerScreen.x, centerScreen.y, _mainCamera.nearClipPlane + 10));
            _mainCamera.transform.position = savedPosition;
            
            Vector3 position = new Vector3(worldCenter.x, worldCenter.y + Offset, savedPosition.z);
            _mainCamera.transform.position = position;
        }

        private Camera GetUICamera()
        {
            GameObject uiCameraObj = GameObject.FindGameObjectWithTag("UICamera");
            if (uiCameraObj != null)
            {
                return uiCameraObj.GetComponent<Camera>();
            }
            return null;
        }

        private Rect GetScreenRect(RectTransform rectTransform, Camera uiCamera)
        {
            Vector3[] corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            
            Vector3 bottomLeft = uiCamera.WorldToScreenPoint(corners[0]);
            Vector3 topRight = uiCamera.WorldToScreenPoint(corners[2]);
            
            float width = topRight.x - bottomLeft.x;
            float height = topRight.y - bottomLeft.y;
            
            return new Rect(bottomLeft.x, bottomLeft.y, width, height);
        }

        private Vector3 GetWorldCenter(RectTransform rectTransform, Camera uiCamera)
        {
            Vector3[] corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            
            Vector3 center = (corners[0] + corners[2]) * 0.5f;
            Vector3 screenPoint = uiCamera.WorldToScreenPoint(center);
            
            Vector3 savedPosition = _mainCamera.transform.position;
            _mainCamera.transform.position = new Vector3(0, 0, savedPosition.z);
            Vector3 worldCenter = _mainCamera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, _mainCamera.nearClipPlane + 10));
            _mainCamera.transform.position = savedPosition;
            
            return worldCenter;
        }
    }
}