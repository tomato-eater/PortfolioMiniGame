using System;

namespace KTC.UI
{
    /// <summary>
    /// メッセージの指示用のクラス
    /// </summary>
    public class MessageUIManager
    {
        /// <summary>
        /// 普通のメッセージを出すためのイベント
        /// </summary>
        public event Action<string> NormalEvent = null;

        /// <summary>
        /// メッセージを表示・徐々に薄くする
        /// </summary>
        /// <param name="message">表示したい内容</param>
        public void NormalMessage(string message)
        {
            NormalEvent?.Invoke(message);
        }
    }
}