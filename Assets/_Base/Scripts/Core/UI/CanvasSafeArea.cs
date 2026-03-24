using UnityEngine;

namespace Base
{
    // nâng UI lên chút khi có Banner
    // ỏ Home và gameplay
    public class CanvasSafeArea : MonoBehaviour
    {
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private float bannerHeight = 168;

        private void Awake()
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }
        }

        // private void Start()
        // {
        //     if (MaxAds.Instance.hasBanner)
        //         OnShowBanner();
        //     else
        //         OnHideBanner();
        // }

        /// <summary>
        /// Hiển thị banner 
        /// </summary>
        [Button]
        public void OnShowBanner()
        {
            rectTransform.offsetMin = new Vector2(rectTransform.offsetMin.x, this.bannerHeight);
        }

        /// <summary>
        /// Ẩn banner - Set bottom = 0
        /// </summary>
        [Button]
        public void OnHideBanner()
        {
            rectTransform.offsetMin = new Vector2(rectTransform.offsetMin.x, 0f);
        }
    }
}