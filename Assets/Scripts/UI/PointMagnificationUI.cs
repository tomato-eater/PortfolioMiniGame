using UnityEngine;
using UnityEngine.UI;

namespace KTC.UI
{
    /// <summary>
    /// Score倍率テキストを管理するクラス
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class PointMagnificationUI : MonoBehaviour
    {
        [SerializeField, HideInInspector] private Text _text = null;

        private void OnValidate()
        {
            _text = GetComponent<Text>();
        }

        private void OnEnable()
        {
            //内容を初期化
            _text.text = Common.Consts.INITIAL_VALUE.ToString();
            //イベントの追加
            UIManager.Instance.Magnification.PointMagnificationEvent += ChangeValue;
        }

        private void OnDisable()
        {
            //イベントの削除
            if (UIManager.Instance != null)
            {
                UIManager.Instance.Magnification.PointMagnificationEvent -= ChangeValue;
            }
        }

        /// <summary>
        /// 表示内容の変更
        /// </summary>
        /// <param name="mag"></param>
        private void ChangeValue(int mag)
        {
            _text.text = mag.ToString();
        }
    }
}