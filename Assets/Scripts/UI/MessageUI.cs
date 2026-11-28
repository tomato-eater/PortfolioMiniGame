using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace KTC.UI
{
    /// <summary>
    /// メッセージテキストを管理するクラス
    /// </summary>
    [RequireComponent(typeof(Text), typeof(Outline))]
    public class MessageUI : MonoBehaviour
    {
        [SerializeField] private float _alphaSpeed = 1.5f;

        [SerializeField, HideInInspector] private Text _text = null;
        [SerializeField, HideInInspector] private Outline _outline = null;

        private CancellationTokenSource _normal = null;

        private void OnValidate()
        {
            _text = GetComponent<Text>();
            _outline = GetComponent<Outline>();
        }

        private void Start()
        {
        }

        private void OnEnable()
        {
            //イベントの登録
            UIManager.Instance.Message.NormalEvent += Normal;
        }

        private void OnDisable()
        {
            //イベントの削除
            if (UIManager.Instance != null)
            {
                UIManager.Instance.Message.NormalEvent -= Normal;
            }
            //非同期処理の停止
            if (_normal != null && !_normal.IsCancellationRequested)
            {
                _normal.Cancel();
            }
        }

        private void OnDestroy()
        {
            //非同期処理の停止・削除
            if (_normal != null)
            {
                if (!_normal.IsCancellationRequested)
                {
                    _normal.Cancel();
                }
                _normal.Dispose();
                _normal = null;
            }
        }

        /// <summary>
        /// テキストを表示・徐々にAlpha値を下げる
        /// </summary>
        /// <param name="message"></param>
        private void Normal(string message)
        {
            _text.text = message;

            Color color = _text.color;
            color.a = 1;
            _text.color = color;

            color = _outline.effectColor;
            color.a = 1;
            _outline.effectColor = color;

            if(_normal != null)
            {
                if (!_normal.IsCancellationRequested)
                {
                    _normal.Cancel();
                }
                _normal.Dispose();
                _normal= null;
            }
            //キャンセルトークンの作成
            _normal = new CancellationTokenSource();
            ReduceAlphaAsync().Forget();
        }

        /// <summary>
        /// Alpha値が下がりきるまで確認するためだけの関数
        /// </summary>
        /// <returns></returns>
        private async UniTask ReduceAlphaAsync()
        {
            while (_text.color.a != 0 || _outline.effectColor.a != 0)
            {
                await UniTask.Yield(cancellationToken: _normal.Token);
                _text.color = ChangeAlpha(_text.color);
                _outline.effectColor = ChangeAlpha(_outline.effectColor);
            }
        }

        /// <summary>
        /// 徐々にAlpha値を下げるだけの関数
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        private Color ChangeAlpha(Color color)
        {
            color.a = Mathf.MoveTowards(color.a, 0, _alphaSpeed * Time.deltaTime);
            return color;
        }

    }
}