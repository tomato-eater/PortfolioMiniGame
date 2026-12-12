using UnityEngine;
using UnityEngine.UI;

namespace KTC.UI
{
    /// <summary>
    /// スコアテキストを管理するクラス
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField, HideInInspector] private Text _text = null;

        private void OnValidate()
        {
            _text = GetComponent<Text>();
        }

        private void OnEnable()
        {
            //表示内容の初期化
            _text.text = 0.ToString();
            //イベントの追加
            UIManager.Instance.Score.ScoreEvent += ChangeScore;
        }

        private void OnDisable()
        {
            //イベントの削除
            if (UIManager.Instance != null)
            {
                UIManager.Instance.Score.ScoreEvent -= ChangeScore;
            }
        }

        /// <summary>
        /// 表示内容の変更
        /// </summary>
        /// <param name="score"></param>
        private void ChangeScore(int score)
        {
            _text.text = score.ToString();
        }
    }
}