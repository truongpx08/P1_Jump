using UnityEngine;

namespace Base
{
    /// <summary>
    /// Safe area implementation for notched mobile devices. Usage:
    ///  (1) Add this component to the top level of any GUI panel. 
    ///  (2) If the panel uses a full screen background image, then create an immediate child and put the component on that instead, with all other elements childed below it.
    ///      This will allow the background image to stretch to the full extents of the screen behind the notch, which looks nicer.
    ///  (3) For other cases that use a mixture of full horizontal and vertical background stripes, use the Conform X & Y controls on separate elements as needed.
    /// </summary>
    public class SafeArea : MonoBehaviour
    {
        #region Simulations

        /// <summary>
        /// Simulation device that uses safe area due to a physical notch or software home bar. For use in Editor only.
        /// </summary>
        public enum SimDevice
        {
            None,
            iPhoneX,
            iPhoneXsMax,
            Pixel3XL_LSL,
            Pixel3XL_LSR
        }

        /// <summary>
        /// Simulation mode for use in editor only. This can be edited at runtime to toggle between different safe areas.
        /// </summary>
        public static SimDevice Sim = SimDevice.None;

        // Cache các giá trị normalized safe area để tránh tạo mới mỗi lần
        private static readonly Rect[] NSA_iPhoneX = new Rect[]
        {
            new Rect(0f, 102f / 2436f, 1f, 2202f / 2436f), // Portrait
            new Rect(132f / 2436f, 63f / 1125f, 2172f / 2436f, 1062f / 1125f) // Landscape
        };

        private static readonly Rect[] NSA_iPhoneXsMax = new Rect[]
        {
            new Rect(0f, 102f / 2688f, 1f, 2454f / 2688f), // Portrait
            new Rect(132f / 2688f, 63f / 1242f, 2424f / 2688f, 1179f / 1242f) // Landscape
        };

        private static readonly Rect[] NSA_Pixel3XL_LSL = new Rect[]
        {
            new Rect(0f, 0f, 1f, 2789f / 2960f), // Portrait
            new Rect(0f, 0f, 2789f / 2960f, 1f) // Landscape
        };

        private static readonly Rect[] NSA_Pixel3XL_LSR = new Rect[]
        {
            new Rect(0f, 0f, 1f, 2789f / 2960f), // Portrait
            new Rect(171f / 2960f, 0f, 2789f / 2960f, 1f) // Landscape
        };

        #endregion

        [SerializeField] private bool conformX = true; // Conform to screen safe area on X-axis
        [SerializeField] private bool conformY = true; // Conform to screen safe area on Y-axis
        [SerializeField] private bool logging = false; // Enable logging for debugging

        private RectTransform _panel;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;
        private ScreenOrientation _lastOrientation = ScreenOrientation.AutoRotation;

        // Cache để tránh allocation
        private Vector2 _anchorMin;
        private Vector2 _anchorMax;

        private void Awake()
        {
            _panel = GetComponent<RectTransform>();

            if (_panel == null)
            {
                Debug.LogError($"Cannot apply safe area - no RectTransform found on {name}");
                Destroy(gameObject);
                return;
            }

            // Khởi tạo giá trị ban đầu
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            _lastOrientation = Screen.orientation;

            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            // Lấy safe area hiện tại
            Rect safeArea = GetSafeArea();

            // Chỉ update khi có thay đổi
            if (HasChanged(safeArea))
            {
                _lastScreenSize.x = Screen.width;
                _lastScreenSize.y = Screen.height;
                _lastOrientation = Screen.orientation;

                ApplySafeArea(safeArea);
            }
        }

        // Tách logic kiểm tra thay đổi để code rõ ràng hơn
        private bool HasChanged(Rect safeArea)
        {
            return safeArea != _lastSafeArea
                   || Screen.width != _lastScreenSize.x
                   || Screen.height != _lastScreenSize.y
                   || Screen.orientation != _lastOrientation;
        }

        private Rect GetSafeArea()
        {
            Rect safeArea = Screen.safeArea;

#if UNITY_EDITOR
            if (Sim != SimDevice.None)
            {
                safeArea = GetSimulatedSafeArea();
            }
#endif

            return safeArea;
        }

#if UNITY_EDITOR
        // Tách logic simulation để dễ maintain
        private Rect GetSimulatedSafeArea()
        {
            Rect[] nsaArray = GetNormalizedSafeAreaArray();
            if (nsaArray == null)
            {
                return new Rect(0, 0, Screen.width, Screen.height);
            }

            // Chọn portrait hoặc landscape
            int index = Screen.height > Screen.width ? 0 : 1;
            Rect nsa = nsaArray[index];

            // Tính toán safe area từ normalized values
            return new Rect(
                Screen.width * nsa.x,
                Screen.height * nsa.y,
                Screen.width * nsa.width,
                Screen.height * nsa.height
            );
        }

        private Rect[] GetNormalizedSafeAreaArray()
        {
            switch (Sim)
            {
                case SimDevice.iPhoneX:
                    return NSA_iPhoneX;
                case SimDevice.iPhoneXsMax:
                    return NSA_iPhoneXsMax;
                case SimDevice.Pixel3XL_LSL:
                    return NSA_Pixel3XL_LSL;
                case SimDevice.Pixel3XL_LSR:
                    return NSA_Pixel3XL_LSR;
                default:
                    return null;
            }
        }
#endif

        private void ApplySafeArea(Rect safeArea)
        {
            _lastSafeArea = safeArea;

            // Apply conform settings
            if (!conformX)
            {
                safeArea.x = 0;
                safeArea.width = Screen.width;
            }

            if (!conformY)
            {
                safeArea.y = 0;
                safeArea.height = Screen.height;
            }

            // Kiểm tra screen state hợp lệ
            if (Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            // Tính anchor coordinates (sử dụng cache để tránh allocation)
            CalculateAnchors(safeArea);

            // Validate anchors trước khi apply (fix cho Samsung devices)
            if (IsValidAnchors())
            {
                _panel.anchorMin = _anchorMin;
                _panel.anchorMax = _anchorMax;
            }

            // Log nếu được bật
            if (logging)
            {
                LogSafeAreaInfo(safeArea);
            }
        }

        // Tính toán anchors, sử dụng cache để tránh allocation
        private void CalculateAnchors(Rect safeArea)
        {
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            _anchorMin.x = safeArea.x / screenWidth;
            _anchorMin.y = safeArea.y / screenHeight;
            _anchorMax.x = (safeArea.x + safeArea.width) / screenWidth;
            _anchorMax.y = (safeArea.y + safeArea.height) / screenHeight;
        }

        // Validate anchors để tránh NaN trên một số Samsung devices
        private bool IsValidAnchors()
        {
            return _anchorMin.x >= 0 && _anchorMin.y >= 0
                                     && _anchorMax.x >= 0 && _anchorMax.y >= 0;
        }

        private void LogSafeAreaInfo(Rect safeArea)
        {
            Debug.LogFormat(
                "New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}",
                name, safeArea.x, safeArea.y, safeArea.width, safeArea.height,
                Screen.width, Screen.height
            );
        }
    }
}