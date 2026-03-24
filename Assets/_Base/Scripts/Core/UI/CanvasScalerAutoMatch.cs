using UnityEngine;
using UnityEngine.UI;
namespace Base
{
    /// <summary>
    /// Tự động điều chỉnh Canvas Scaler Match dựa trên tỷ lệ màn hình
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasScalerAutoMatch : MonoBehaviour
    {
        [SerializeField] private float matchWidth = 0.629f; // Note: Match theo màn hình rộng hơn
        [SerializeField] private float matchHeight; // Note: Match theo màn hình dài hơn
        
        private CanvasScaler canvasScaler;
        private Camera mainCamera;
        private float lastAspect;

        private void Awake()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            mainCamera = Camera.main;
        }

        private void Start()
        {
            Handle();
        }

        private void Update()
        {
            // Chỉ update khi aspect thay đổi
            if (mainCamera == null) return;
            
            float currentAspect = mainCamera.aspect;
            if (!Mathf.Approximately(currentAspect, lastAspect))
            {
                lastAspect = currentAspect;
                Handle();
            }
        }

        [Button]
        private void Handle()
        {
            Debug.Log("Handle Canvas Scale Auto Match");
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null)
                {
                    return;
                }
            }

            Vector2 referenceResolution = canvasScaler.referenceResolution;
            float screenAspect = mainCamera.aspect;
            float referenceAspect = referenceResolution.x / referenceResolution.y;

            // Note: Màn hình dài hơn thì match Height
            canvasScaler.matchWidthOrHeight = screenAspect <= referenceAspect 
                ? matchHeight 
                : matchWidth;
        }

        [Button]
        private void GetRatioScreen()
        {
            float aspectRatio = (float)Screen.width / Screen.height;
            Debug.Log($"Screen Aspect Ratio: {aspectRatio:F3} ({Screen.width}x{Screen.height})");
        }

        [Button]
        private void GetRatioCamera()
        {
            if (Camera.main != null)
            {
                float aspectRatio = Camera.main.aspect;
                Debug.Log($"Camera Aspect Ratio: {aspectRatio:F3}");
            }
            else
            {
                Debug.LogError("No Main Camera");
            }
        }
    }
}
