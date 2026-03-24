using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Base
{
    /// <summary>
    /// Quản lý tiến trình loading
    /// LoadToInitial: 0% → initialTarget% trong initialDuration giây
    /// LoadToComplete: progress hiện tại → 100% trong completeDuration giây
    /// </summary>
    public class LoadingProgress : MonoBehaviour
    {
        // Event để UI hoặc script khác subscribe
        public Action<float> OnProgressChanged;
        public Action OnLoadComplete;

        [Header("Config")]
        [SerializeField] private float initialDuration = 5f; // Thời gian load phase 1
        [SerializeField] private float initialTarget = 80f; // Target phase 1
        [SerializeField] private float completeDuration = 0.5f; // Thời gian load phase 2
        public float CompleteDuration => this.completeDuration;

        [Header("Runtime")]
        [SerializeField] private float progress;

        private Coroutine currentCoroutine;


        /// <summary>
        /// Load từ 0% → initialTarget%
        /// </summary>
        [Button]
        public void LoadToInitial()
        {
            progress = 0;
            StopCurrentCoroutine();
            currentCoroutine = StartCoroutine(LoadToInitialCoroutine());
        }

        /// <summary>
        /// Load từ progress hiện tại → 100%
        /// </summary>
        [Button]
        public async UniTask LoadToComplete()
        {
            StopCurrentCoroutine();
            currentCoroutine = StartCoroutine(LoadToCompleteCoroutine());
            await UniTask.Delay((int)(CompleteDuration * 1000));
        }

        private IEnumerator LoadToInitialCoroutine()
        {
            float time = 0f;
            float startProgress = 0f;

            while (time < initialDuration)
            {
                time += Time.deltaTime;
                progress = Mathf.Lerp(startProgress, initialTarget, time / initialDuration);
                OnProgressChanged?.Invoke(progress);
                yield return null;
            }

            progress = initialTarget;
            OnProgressChanged?.Invoke(progress);
        }

        private IEnumerator LoadToCompleteCoroutine()
        {
            float startProgress = progress;
            float time = 0f;

            while (time < completeDuration)
            {
                time += Time.deltaTime;
                progress = Mathf.Lerp(startProgress, 100f, time / completeDuration);
                OnProgressChanged?.Invoke(progress);
                yield return null;
            }

            progress = 100f;
            OnProgressChanged?.Invoke(progress);
            OnLoadComplete?.Invoke();
        }

        private void StopCurrentCoroutine()
        {
            if (currentCoroutine != null)
            {
                StopCoroutine(currentCoroutine);
                currentCoroutine = null;
            }
        }
    }
}