using UnityEngine;

namespace Base
{
    /// <summary>
    /// Kiểm tra kết nối mạng
    /// </summary>
    public static class NetworkHelper
    {
        /// <summary>
        /// Kiểm tra có mạng không
        /// </summary>
        public static bool HasInternet()
        {
            return Application.internetReachability != NetworkReachability.NotReachable;
        }

        /// <summary>
        /// Kiểm tra đang dùng WiFi
        /// </summary>
        public static bool IsWiFi()
        {
            return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
        }

        /// <summary>
        /// Kiểm tra đang dùng 3G/4G/5G
        /// </summary>
        public static bool IsMobileData()
        {
            return Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;
        }

        /// <summary>
        /// Lấy trạng thái mạng dạng text
        /// </summary>
        public static string GetNetworkStatus()
        {
            switch (Application.internetReachability)
            {
                case NetworkReachability.NotReachable:
                    return "Không có mạng";
                case NetworkReachability.ReachableViaLocalAreaNetwork:
                    return "WiFi";
                case NetworkReachability.ReachableViaCarrierDataNetwork:
                    return "Mobile Data";
                default:
                    return "Unknown";
            }
        }
    }
}