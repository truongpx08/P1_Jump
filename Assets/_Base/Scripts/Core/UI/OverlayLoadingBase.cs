using UnityEngine;
using UnityEngine.UI;

namespace Base
{
    /// <summary>
    /// Base class cho các overlay loading - tự động lắng nghe SceneLoader
    /// </summary>
    public abstract class OverlayLoadingBase : MonoBehaviour
    {
        [SerializeField] protected Image imageProgress;

        protected virtual void OnEnable()
        {
            // Note: Đăng ký callback từ SceneLoader
            // LoadingProgress.Instance.OnProgressChanged += UpdateProgress;
            ResetProgress();
        }

        protected virtual void OnDisable()
        {
            // Note: Hủy đăng ký callback
            // LoadingProgress.Instance.OnProgressChanged -= UpdateProgress;
        }

        /// <summary>
        /// Update fill amount của progress bar
        /// </summary>
        /// <param name="progress">Giá trị từ 0 đến 1</param>
        protected virtual void UpdateProgress(float progress)
        {
            if (imageProgress != null)
            {
                imageProgress.fillAmount = Mathf.Clamp01(progress / 100f);
            }
        }

        /// <summary>
        /// Reset progress về 0
        /// </summary>
        protected void ResetProgress()
        {
            UpdateProgress(0f);
        }

        public void Show()
        {
            this.gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            this.gameObject.SetActive(false);
        }
    }
}