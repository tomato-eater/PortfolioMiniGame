using UnityEngine;

namespace KTC.UI
{
    /// <summary>
    /// UIを司るクラス
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        /// <summary>
        /// UIの
        /// </summary>
        public static UIManager Instance { get; private set; } = null;

        /// <summary>
        /// メッセージUIの
        /// </summary>
        public MessageUIManager Message { get; private set; } = new();

        /// <summary>
        /// ポイント倍率UIの
        /// </summary>
        public PointMagnificationUIManager Magnification { get; private set; } = new();

        /// <summary>
        /// スコアのUIの
        /// </summary>
        public ScoreUIManager Score { get; private set; } = new();


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}