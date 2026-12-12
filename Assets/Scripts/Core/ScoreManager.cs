using UnityEngine;

namespace KTC.Core
{
    /// <summary>
    /// スコアを管理するクラス
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; } = null;

        public int Score { get; private set; } = 0;
        private float _scoreMag = 1;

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

        /// <summary>
        /// ポイントをスコアに足す
        /// </summary>
        /// <param name="addScore">足したい値</param>
        public void AddScore(int addScore)
        {
            Score += (int)(addScore * _scoreMag);
            if (UI.UIManager.Instance)
            {
                UI.UIManager.Instance.Score.ChangeScore(Score);
            }
            else
            {
                Debug.LogError($"UIManagerの生成がされていない");
            }
        }

        /// <summary>
        /// 倍率を上げる
        /// </summary>
        /// <param name="mag">足したい値</param>
        public void AddMag(float mag)
        {
            _scoreMag += mag;
            if (UI.UIManager.Instance)
            {
                UI.UIManager.Instance.Magnification.ChangeMagnification(_scoreMag);
            }
            else
            {
                Debug.LogError($"UIManagerの生成がされていない");
            }   
        }
    }
}