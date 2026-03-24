using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Base
{
    /// <summary>
    /// Quản lý load/unload scene bất đồng bộ
    /// </summary>
    public class SceneLoader
    {
        // Note: Event để update progress bar
        public static Action<float> OnProgressChanged;

        /// <summary>
        /// Load scene bất đồng bộ (mượt mà)
        /// </summary>
        /// <param name="sceneName">Tên scene (phải có trong Build Settings)</param>
        /// <param name="mode">Single: Đóng scene cũ | Additive: Giữ scene cũ</param>
        /// <param name="minLoadTime">Thời gian load tối thiểu (giây) - để người chơi thấy loading</param>
        public static async UniTask LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single,
            float minLoadTime = 0)
        {
            // Note: Dọn rác trước khi load để giảm lag
            CleanupMemory();

            float startTime = Time.time;

            // Note: Bắt đầu load scene
            var op = SceneManager.LoadSceneAsync(sceneName, mode);

            if (op == null) return;

            // Note: Không cho scene tự động activate
            op.allowSceneActivation = false;

            // Note: Giảm priority để không làm đơ game
            Application.backgroundLoadingPriority = ThreadPriority.Low;

            // Note: Chờ load đến 90%
            while (op.progress < 0.9f)
            {
                // Note: Progress từ 0 đến 0.9
                float progress = op.progress / 0.9f;
                OnProgressChanged?.Invoke(progress);

                await UniTask.Yield();
            }

            // Note: Đợi đủ minLoadTime (tránh loading quá nhanh)
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < minLoadTime)
            {
                // ✅ SỬA: Tính toán đúng thời gian còn lại
                float targetTime = startTime + minLoadTime;

                // Note: Fake progress từ 0.9 đến 1.0
                while (Time.time < targetTime)
                {
                    // ✅ Tính progress dựa trên thời gian thực tế
                    float currentTime = Time.time - startTime;
                    float fakeProgress = Mathf.Lerp(0.9f, 1f, currentTime / minLoadTime);
                    OnProgressChanged?.Invoke(Mathf.Clamp01(fakeProgress));

                    await UniTask.Yield();
                }
            }

            // Note: Set progress = 1
            OnProgressChanged?.Invoke(1f);

            // Note: Activate scene
            op.allowSceneActivation = true;

            // Note: Đợi scene activate xong
            while (!op.isDone)
            {
                await UniTask.Yield();
            }

            // Note: Khôi phục priority về mặc định
            Application.backgroundLoadingPriority = ThreadPriority.Normal;
        }

        /// <summary>
        /// Dọn memory trước khi load scene
        /// </summary>
        private static void CleanupMemory()
        {
            // Note: Giải phóng tài nguyên không dùng
            Resources.UnloadUnusedAssets();

            // Note: Chạy Garbage Collector
            GC.Collect();

            Debug.Log("[SceneLoader] Đã dọn memory");
        }

        /// <summary>
        /// Unload scene (chỉ dùng cho Additive mode)
        /// </summary>
        /// <param name="sceneName">Tên scene cần unload</param>
        public static async UniTask UnloadScene(string sceneName)
        {
            // Note: Unload scene và giải phóng memory
            var op = SceneManager.UnloadSceneAsync(sceneName);

            // Note: Chờ unload xong
            while (op != null && !op.isDone)
            {
                await UniTask.Yield();
            }

            // Note: Dọn memory sau khi unload
            CleanupMemory();
        }

        /// <summary>
        /// Unload scene (chỉ dùng cho Additive mode)
        /// </summary>
        public static async UniTask UnloadScene(Scene scene)
        {
            // Note: Unload scene và giải phóng memory
            var op = SceneManager.UnloadSceneAsync(scene);

            // Note: Chờ unload xong
            while (op != null && !op.isDone)
            {
                await UniTask.Yield();
            }

            // Note: Dọn memory sau khi unload
            CleanupMemory();
        }
    }
}