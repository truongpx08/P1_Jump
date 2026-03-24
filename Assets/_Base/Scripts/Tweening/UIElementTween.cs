using DG.Tweening;
using UnityEngine;

namespace Base
{
    /// <summary>
    /// Component animation cho UI Element - Hỗ trợ Enter và Exit animation
    /// Sử dụng DOTween để tạo hiệu ứng mượt mà
    /// </summary>
    public class UIElementTween : MonoBehaviour
    {
        #region Serialized Fields

        #region Component References

        [Tooltip("RectTransform của UI Element này")]
        [SerializeField] private RectTransform rectTransform;

        [Tooltip("CanvasGroup để điều khiển fade (alpha)")]
        [SerializeField] private CanvasGroup canvasGroup;

        #endregion

        #region Global Settings

        [Header("Global Settings")]
        [Tooltip("Tự động play Enter Animation khi GameObject được enable")]
        [SerializeField] private bool playEnterOnEnable = true;

        [Tooltip("Tự động play Exit Animation khi GameObject bị disable")]
        [SerializeField] private bool playExitOnDisable = false;

        #endregion

        #region Enter Animation Configs

        [Header("=== ENTER TWEENS ===")]
        [Tooltip("Cấu hình animation di chuyển khi Enter")]
        [SerializeField] private EnterMoveConfig enterMove = new();

        [Tooltip("Cấu hình animation fade (alpha) khi Enter")]
        [SerializeField] private EnterFadeConfig enterFade = new();

        [Tooltip("Cấu hình animation scale khi Enter")]
        [SerializeField] private EnterScaleConfig enterScale = new();

        #endregion

        #region Exit Animation Configs

        [Header("=== EXIT TWEENS ===")]
        [Space(5)]
        [Tooltip("Sử dụng Enter Move config đảo ngược cho Exit (inside → outside)")]
        [SerializeField] private bool useEnterMoveAsExit = true;

        [ShowIf("useEnterMoveAsExit", false)]
        [Tooltip("Cấu hình riêng cho Exit Move (chỉ dùng khi useEnterMoveAsExit = false)")]
        [SerializeField] private ExitMoveConfig exitMove = new();

        [Space(5)]
        [Tooltip("Sử dụng Enter Fade config đảo ngược cho Exit (endAlpha → startAlpha)")]
        [SerializeField] private bool useEnterFadeAsExit = true;

        [ShowIf("useEnterFadeAsExit", false)]
        [Tooltip("Cấu hình riêng cho Exit Fade (chỉ dùng khi useEnterFadeAsExit = false)")]
        [SerializeField] private ExitFadeConfig exitFade = new();

        [Space(5)]
        [Tooltip("Sử dụng Enter Scale config đảo ngược cho Exit (endScale → startScale)")]
        [SerializeField] private bool useEnterScaleAsExit = true;

        [ShowIf("useEnterScaleAsExit", false)]
        [Tooltip("Cấu hình riêng cho Exit Scale (chỉ dùng khi useEnterScaleAsExit = false)")]
        [SerializeField] private ExitScaleConfig exitScale = new();

        #endregion

        #endregion

        #region Private Fields

        /// <summary>
        /// Sequence hiện tại đang chạy (để có thể kill khi cần)
        /// </summary>
        private Sequence currentSequence;

        #endregion

        #region Unity Lifecycle

        private void OnEnable()
        {
            if (playEnterOnEnable)
            {
                PlayEnterAnimation();
            }
        }

        private void OnDisable()
        {
            // Kill sequence hiện tại để tránh memory leak
            currentSequence?.Kill();
            //
            // if (playExitOnDisable)
            // {
            //     PlayExitAnimation();
            // }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Play Enter Animation - Di chuyển UI vào màn hình
        /// </summary>
        public void PlayEnterAnimation()
        {
            // Kill sequence cũ nếu đang chạy
            currentSequence?.Kill();

            // Tạo sequence mới
            currentSequence = DOTween.Sequence();
            AddEnterAnimations(currentSequence);
            currentSequence.Play();
        }

        /// <summary>
        /// Play Exit Animation - Di chuyển UI ra khỏi màn hình
        /// </summary>
        public void PlayExitAnimation()
        {
            // Kill sequence cũ nếu đang chạy
            currentSequence?.Kill();

            // Tạo sequence mới
            currentSequence = DOTween.Sequence();
            AddExitAnimations(currentSequence);
            currentSequence.Play();
        }

        #endregion

        #region Enter Animation Logic

        /// <summary>
        /// Thêm các Enter Animations vào Sequence
        /// Sử dụng Insert() để chạy đồng thời (kể cả khi có delay khác nhau)
        /// </summary>
        private void AddEnterAnimations(Sequence sequence)
        {
            AddEnterMove(sequence);
            AddEnterFade(sequence);
            AddEnterScale(sequence);
        }

        /// <summary>
        /// Thêm Enter Move Animation
        /// </summary>
        private void AddEnterMove(Sequence sequence)
        {
            if (!enterMove.enabled) return;

            // Lưu vị trí hiện tại trước khi thay đổi
            Vector2 currentPosition = rectTransform.anchoredPosition;

            // Set vị trí bắt đầu (outside)
            rectTransform.anchoredPosition = enterMove.outsidePos;

            // Xác định vị trí đích
            Vector2 targetPos = enterMove.useCurrentAsInside
                ? currentPosition // Dùng vị trí hiện tại
                : enterMove.insidePos; // Dùng vị trí config

            // Tạo tween (KHÔNG set delay ở đây)
            Tween moveTween = rectTransform
                .DOAnchorPos(targetPos, enterMove.duration)
                .SetEase(enterMove.easeCurve);

            // Note: Insert tại thời điểm delayTime (chạy đồng thời với các tween khác cùng delay)
            sequence.Insert(enterMove.delayTime, moveTween);
        }

        /// <summary>
        /// Thêm Enter Fade Animation
        /// </summary>
        private void AddEnterFade(Sequence sequence)
        {
            if (!enterFade.enabled) return;
            if (!HasCanvasGroup()) return;

            // Set alpha bắt đầu
            canvasGroup.alpha = enterFade.startAlpha;

            // Tạo tween fade (KHÔNG set delay ở đây)
            Tween fadeTween = canvasGroup
                .DOFade(enterFade.endAlpha, enterFade.duration)
                .SetEase(enterFade.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(enterFade.delayTime, fadeTween);
        }

        private bool HasCanvasGroup()
        {
            return this.canvasGroup;
        }

        /// <summary>
        /// Thêm Enter Scale Animation
        /// </summary>
        private void AddEnterScale(Sequence sequence)
        {
            if (!enterScale.enabled) return;

            // Set scale bắt đầu
            rectTransform.localScale = enterScale.startScale;

            // Tạo tween scale (KHÔNG set delay ở đây)
            Tween scaleTween = rectTransform
                .DOScale(enterScale.endScale, enterScale.duration)
                .SetEase(enterScale.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(enterScale.delayTime, scaleTween);
        }

        #endregion

        #region Exit Animation Logic

        /// <summary>
        /// Thêm các Exit Animations vào Sequence
        /// Sử dụng Insert() để chạy đồng thời (kể cả khi có delay khác nhau)
        /// </summary>
        private void AddExitAnimations(Sequence sequence)
        {
            AddExitMove(sequence);
            AddExitFade(sequence);
            AddExitScale(sequence);
        }

        /// <summary>
        /// Thêm Exit Move Animation
        /// </summary>
        private void AddExitMove(Sequence sequence)
        {
            // Case 1: Dùng Enter Move đảo ngược
            if (useEnterMoveAsExit && enterMove.enabled)
            {
                AddExitMoveUsingEnterConfig(sequence);
                return;
            }

            // Case 2: Dùng Exit Move config riêng
            if (exitMove.enabled && !useEnterMoveAsExit)
            {
                AddExitMoveUsingExitConfig(sequence);
            }
        }

        /// <summary>
        /// Exit Move sử dụng Enter config đảo ngược (inside → outside)
        /// </summary>
        private void AddExitMoveUsingEnterConfig(Sequence sequence)
        {
            // Set vị trí bắt đầu nếu cần
            if (!enterMove.useCurrentAsInside)
            {
                rectTransform.anchoredPosition = enterMove.insidePos;
            }

            // Tween về outside position (KHÔNG set delay)
            Tween moveTween = rectTransform
                .DOAnchorPos(enterMove.outsidePos, enterMove.duration)
                .SetEase(enterMove.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(enterMove.delayTime, moveTween);
        }

        /// <summary>
        /// Exit Move sử dụng Exit config riêng
        /// </summary>
        private void AddExitMoveUsingExitConfig(Sequence sequence)
        {
            // Lưu vị trí hiện tại
            Vector2 currentPosition = rectTransform.anchoredPosition;

            // Set vị trí bắt đầu
            rectTransform.anchoredPosition = exitMove.outsidePos;

            // Xác định vị trí đích
            Vector2 targetPos = exitMove.useCurrentAsInside
                ? currentPosition
                : exitMove.insidePos;

            // Tạo tween (KHÔNG set delay)
            Tween moveTween = rectTransform
                .DOAnchorPos(targetPos, exitMove.duration)
                .SetEase(exitMove.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(exitMove.delayTime, moveTween);
        }

        /// <summary>
        /// Thêm Exit Fade Animation
        /// </summary>
        private void AddExitFade(Sequence sequence)
        {
            if (!HasCanvasGroup()) return;
            // Case 1: Dùng Enter Fade đảo ngược
            if (useEnterFadeAsExit && enterFade.enabled)
            {
                AddExitFadeUsingEnterConfig(sequence);
                return;
            }

            // Case 2: Dùng Exit Fade config riêng
            if (exitFade.enabled && !useEnterFadeAsExit)
            {
                AddExitFadeUsingExitConfig(sequence);
            }
        }

        /// <summary>
        /// Exit Fade sử dụng Enter config đảo ngược (endAlpha → startAlpha)
        /// </summary>
        private void AddExitFadeUsingEnterConfig(Sequence sequence)
        {
            // Set alpha bắt đầu = endAlpha của Enter
            canvasGroup.alpha = enterFade.endAlpha;

            // Fade về startAlpha (KHÔNG set delay)
            Tween fadeTween = canvasGroup
                .DOFade(enterFade.startAlpha, enterFade.duration)
                .SetEase(enterFade.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(enterFade.delayTime, fadeTween);
        }

        /// <summary>
        /// Exit Fade sử dụng Exit config riêng (startAlpha → endAlpha)
        /// </summary>
        private void AddExitFadeUsingExitConfig(Sequence sequence)
        {
            // Set alpha bắt đầu
            canvasGroup.alpha = exitFade.startAlpha;

            // Fade đến endAlpha (KHÔNG set delay)
            Tween fadeTween = canvasGroup
                .DOFade(exitFade.endAlpha, exitFade.duration)
                .SetEase(exitFade.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(exitFade.delayTime, fadeTween);
        }

        /// <summary>
        /// Thêm Exit Scale Animation
        /// </summary>
        private void AddExitScale(Sequence sequence)
        {
            // Case 1: Dùng Enter Scale đảo ngược
            if (useEnterScaleAsExit && enterScale.enabled)
            {
                AddExitScaleUsingEnterConfig(sequence);
                return;
            }

            // Case 2: Dùng Exit Scale config riêng
            if (exitScale.enabled && !useEnterScaleAsExit)
            {
                AddExitScaleUsingExitConfig(sequence);
            }
        }

        /// <summary>
        /// Exit Scale sử dụng Enter config đảo ngược (endScale → startScale)
        /// </summary>
        private void AddExitScaleUsingEnterConfig(Sequence sequence)
        {
            // Set scale bắt đầu = endScale của Enter
            rectTransform.localScale = enterScale.endScale;

            // Scale về startScale (KHÔNG set delay)
            Tween scaleTween = rectTransform
                .DOScale(enterScale.startScale, enterScale.duration)
                .SetEase(enterScale.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(enterScale.delayTime, scaleTween);
        }

        /// <summary>
        /// Exit Scale sử dụng Exit config riêng (startScale → endScale)
        /// </summary>
        private void AddExitScaleUsingExitConfig(Sequence sequence)
        {
            // Set scale bắt đầu
            rectTransform.localScale = exitScale.startScale;

            // Scale đến endScale (KHÔNG set delay)
            Tween scaleTween = rectTransform
                .DOScale(exitScale.endScale, exitScale.duration)
                .SetEase(exitScale.easeCurve);

            // Note: Insert tại thời điểm delayTime
            sequence.Insert(exitScale.delayTime, scaleTween);
        }

        #endregion

        #region Inspector Buttons

        [Button("🔧 Auto Set Component")]
        private void AutoSetComponent()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();

            Debug.Log($"[UIElementTween] Auto set components complete!\n" +
                      $"RectTransform: {(rectTransform != null ? "✓" : "✗")}\n" +
                      $"CanvasGroup: {(canvasGroup != null ? "✓" : "✗")}");
        }

        [Button("▶️ Play Enter Animation")]
        private void TestPlayEnter()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[UIElementTween] ⚠️ Chỉ có thể test animation khi đang Play Unity!");
                return;
            }

            Debug.Log("[UIElementTween] ▶️ Playing Enter Animation...");
            PlayEnterAnimation();
        }

        [Button("◀️ Play Exit Animation")]
        private void TestPlayExit()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[UIElementTween] ⚠️ Chỉ có thể test animation khi đang Play Unity!");
                return;
            }

            Debug.Log("[UIElementTween] ◀️ Playing Exit Animation...");
            PlayExitAnimation();
        }

        #endregion
    }

    #region Config Classes

    /// <summary>
    /// Base Config chung cho tất cả animation
    /// Chứa các thuộc tính cơ bản: enabled, duration, delay, ease
    /// </summary>
    [System.Serializable]
    public class BaseTweenConfig
    {
        [Tooltip("☑ Bật animation này | ☐ Tắt animation này")]
        public bool enabled = false;

        [ShowIf("enabled")]
        [Tooltip("Thời gian diễn ra animation (giây)\nVí dụ: 0.5 = animation chạy trong 0.5 giây")]
        public float duration = 0.5f;

        [ShowIf("enabled")]
        [Tooltip("Thời gian delay trước khi bắt đầu animation (giây)\nVí dụ: 0.2 = đợi 0.2s rồi mới bắt đầu")]
        public float delayTime = 0f;

        [ShowIf("enabled")]
        [Tooltip("Đường cong ease của animation\nLinear = đều | EaseInOut = mượt | Custom = tự vẽ curve")]
        public AnimationCurve easeCurve = AnimationCurve.Linear(0, 0, 1, 1);
    }

    #region Enter Configs

    /// <summary>
    /// Config cho Enter Move Animation
    /// Di chuyển UI từ outside position vào inside position
    /// </summary>
    [System.Serializable]
    public class EnterMoveConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Tooltip("☑ Dùng vị trí hiện tại (lúc GameObject enable) làm vị trí đích\n" +
                 "☐ Dùng insidePos làm vị trí đích\n\n" +
                 "Hữu ích khi muốn di chuyển từ outsidePos về đúng vị trí hiện tại trong Scene")]
        public bool useCurrentAsInside;

        [ShowIf("enabled")]
        [Tooltip("Vị trí BÊN NGOÀI (điểm bắt đầu)\n" +
                 "Animation sẽ bắt đầu từ vị trí này\n\n" +
                 "Ví dụ: (-1000, 0) = bắt đầu từ bên trái màn hình")]
        public Vector2 outsidePos = Vector2.zero;

        [ShowIf("enabled")]
        [Tooltip("Vị trí BÊN TRONG (điểm kết thúc)\n" +
                 "Animation sẽ di chuyển đến vị trí này\n\n" +
                 "Chỉ dùng khi useCurrentAsInside = false")]
        public Vector2 insidePos = Vector2.zero;
    }

    /// <summary>
    /// Config cho Enter Fade Animation
    /// Fade UI từ startAlpha đến endAlpha
    /// </summary>
    [System.Serializable]
    public class EnterFadeConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Range(0f, 1f)]
        [Tooltip("Alpha BAN ĐẦU (độ trong suốt)\n" +
                 "0 = hoàn toàn trong suốt (vô hình)\n" +
                 "1 = hoàn toàn đục (hiện rõ)\n\n" +
                 "Animation sẽ bắt đầu từ alpha này")]
        public float startAlpha = 0f;

        [ShowIf("enabled")]
        [Range(0f, 1f)]
        [Tooltip("Alpha KẾT THÚC (độ trong suốt)\n" +
                 "0 = hoàn toàn trong suốt (vô hình)\n" +
                 "1 = hoàn toàn đục (hiện rõ)\n\n" +
                 "Animation sẽ fade đến alpha này")]
        public float endAlpha = 1f;
    }

    /// <summary>
    /// Config cho Enter Scale Animation
    /// Scale UI từ startScale đến endScale
    /// </summary>
    [System.Serializable]
    public class EnterScaleConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Tooltip("Scale BAN ĐẦU\n" +
                 "(0,0,0) = không hiện\n" +
                 "(1,1,1) = kích thước bình thường\n" +
                 "(2,2,2) = gấp đôi kích thước\n\n" +
                 "Animation sẽ bắt đầu từ scale này")]
        public Vector3 startScale = Vector3.zero;

        [ShowIf("enabled")]
        [Tooltip("Scale KẾT THÚC\n" +
                 "(0,0,0) = không hiện\n" +
                 "(1,1,1) = kích thước bình thường\n" +
                 "(2,2,2) = gấp đôi kích thước\n\n" +
                 "Animation sẽ scale đến giá trị này")]
        public Vector3 endScale = Vector3.one;
    }

    #endregion

    #region Exit Configs

    /// <summary>
    /// Config cho Exit Move Animation
    /// Di chuyển UI từ inside position ra outside position
    /// </summary>
    [System.Serializable]
    public class ExitMoveConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Tooltip("☑ Dùng vị trí hiện tại làm điểm bắt đầu\n" +
                 "☐ Dùng outsidePos làm điểm bắt đầu\n\n" +
                 "Thường để ☑ để exit từ vị trí hiện tại")]
        public bool useCurrentAsInside = false;

        [ShowIf("enabled")]
        [Tooltip("Vị trí BAN ĐẦU (điểm bắt đầu)\n" +
                 "Chỉ dùng khi useCurrentAsInside = false\n\n" +
                 "Animation sẽ bắt đầu từ vị trí này")]
        public Vector2 outsidePos = Vector2.zero;

        [ShowIf("enabled")]
        [Tooltip("Vị trí CUỐI CÙNG (điểm đích)\n" +
                 "Animation sẽ di chuyển ĐẾN vị trí này\n\n" +
                 "Ví dụ: (1000, 0) = di chuyển ra bên phải màn hình")]
        public Vector2 insidePos = Vector2.zero;
    }

    /// <summary>
    /// Config cho Exit Fade Animation
    /// Fade UI từ startAlpha đến endAlpha (thường là fade out)
    /// </summary>
    [System.Serializable]
    public class ExitFadeConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Range(0f, 1f)]
        [Tooltip("Alpha BAN ĐẦU (độ trong suốt)\n" +
                 "0 = hoàn toàn trong suốt (vô hình)\n" +
                 "1 = hoàn toàn đục (hiện rõ)\n\n" +
                 "Animation sẽ bắt đầu từ alpha này")]
        public float startAlpha = 1f;

        [ShowIf("enabled")]
        [Range(0f, 1f)]
        [Tooltip("Alpha KẾT THÚC (độ trong suốt)\n" +
                 "0 = hoàn toàn trong suốt (vô hình)\n" +
                 "1 = hoàn toàn đục (hiện rõ)\n\n" +
                 "Animation sẽ fade đến alpha này (thường là 0 để biến mất)")]
        public float endAlpha = 0f;
    }

    /// <summary>
    /// Config cho Exit Scale Animation
    /// Scale UI từ startScale đến endScale (thường là scale về 0)
    /// </summary>
    [System.Serializable]
    public class ExitScaleConfig : BaseTweenConfig
    {
        [ShowIf("enabled")]
        [Tooltip("Scale BAN ĐẦU\n" +
                 "(0,0,0) = không hiện\n" +
                 "(1,1,1) = kích thước bình thường\n" +
                 "(2,2,2) = gấp đôi kích thước\n\n" +
                 "Animation sẽ bắt đầu từ scale này")]
        public Vector3 startScale = Vector3.one;

        [ShowIf("enabled")]
        [Tooltip("Scale KẾT THÚC\n" +
                 "(0,0,0) = không hiện (biến mất)\n" +
                 "(1,1,1) = kích thước bình thường\n" +
                 "(2,2,2) = gấp đôi kích thước\n\n" +
                 "Animation sẽ scale đến giá trị này (thường là 0 để biến mất)")]
        public Vector3 endScale = Vector3.zero;
    }

    #endregion

    #endregion
}