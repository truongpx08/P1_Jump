using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Base
{
    public class PopupManager : MonoBehaviour
    {
        private readonly Dictionary<string, GameObject> _loadedPopups = new();

        private GameObject _currentPopup;


        /// <summary>
        /// Hiển thị popup với generic type (auto lấy key từ tên class)
        /// </summary>
        public async UniTask<T> ShowPopup<T>(Action<T> onShown = null) where T : Component
        {
            // Lấy key từ tên class T
            string popupKey = typeof(T).Name;
            Debug.Log($"ShowPopup {popupKey}");
            return await ShowPopupImmediate(popupKey, onShown);
        }

        /// <summary>
        /// Hiển thị popup ngay lập tức (không dùng queue)
        /// </summary>
        private async UniTask<T> ShowPopupImmediate<T>(string popupKey, Action<T> onShown = null) where T : Component
        {
            if (!_loadedPopups.TryGetValue(popupKey, out var prefab))
            {
                prefab = await LoadUIPrefab(popupKey);
                prefab.transform.SetParent(this.transform, false);
                _loadedPopups.Add(popupKey, prefab);
            }

            prefab.SetActive(true);

            // Lấy component T
            var component = prefab.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"[UIPopupManager] Popup '{popupKey}' không có component '{typeof(T).Name}'!");
                return null;
            }

            onShown?.Invoke(component);

            Debug.Log($"[UIPopupManager] Đã hiển thị popup (immediate): {popupKey}");
            return component;
        }

        // ----------------------------------------------------------
        //  CLOSE & HIDE
        // ----------------------------------------------------------

        /// <summary>
        /// Đóng popup hiện tại và mở popup tiếp theo trong queue
        /// </summary>
        public void CloseCurrentPopup()
        {
            // Tắt popup hiện tại
            if (_currentPopup != null)
            {
                _currentPopup.SetActive(false);
                Debug.Log($"[UIPopupManager] Đã đóng popup: {_currentPopup.name}");
                _currentPopup = null;
            }
        }

        /// <summary>
        /// Ẩn popup theo type
        /// </summary>
        public void HidePopup<T>() where T : Component
        {
            string popupKey = typeof(T).Name;
            HidePopup(popupKey);
        }

        /// <summary>
        /// Ẩn popup theo key (không ảnh hưởng queue)
        /// </summary>
        private void HidePopup(string popupKey)
        {
            if (_loadedPopups.TryGetValue(popupKey, out var prefab))
            {
                prefab.SetActive(false);

                // Nếu là popup hiện tại, xử lý queue
                if (_currentPopup == prefab)
                {
                    CloseCurrentPopup();
                }

                Debug.Log($"[UIPopupManager] Đã ẩn popup: {popupKey}");
            }
        }

        // ----------------------------------------------------------
        //  UTILITY METHODS
        // ----------------------------------------------------------
        /// <summary>
        /// Xóa popup đã load khỏi bộ nhớ (theo key)
        /// </summary>
        public void UnloadPopup(string popupKey)
        {
            if (_loadedPopups.TryGetValue(popupKey, out var prefab))
            {
                if (_currentPopup == prefab)
                {
                    _currentPopup = null;
                }

                UnityEngine.Object.Destroy(prefab);
                _loadedPopups.Remove(popupKey);

                Debug.Log($"[UIPopupManager] Đã unload popup: {popupKey}");
            }
        }

        /// <summary>
        /// Xóa tất cả popups đã load
        /// </summary>
        public void UnloadAll()
        {
            foreach (var popup in _loadedPopups.Values)
            {
                if (popup != null)
                    Destroy(popup);
            }

            _loadedPopups.Clear();
            _currentPopup = null;
            Debug.Log("[UIPopupManager] Đã unload tất cả popups");
        }

        /// <summary>
        /// Load UI prefab từ Addressables
        /// </summary>
        private async UniTask<GameObject> LoadUIPrefab(string key)
        {
            var handle = Addressables.InstantiateAsync(key);
            await handle.Task;
            return handle.Result;
        }

        private void OnDestroy()
        {
            UnloadAll();
        }
    }
}