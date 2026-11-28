namespace KTC.Common
{
    /// <summary>
    /// 定数の管理クラス
    /// </summary>
    public class Consts
    {
        /// <summary>
        /// 視差倍率
        /// </summary>
        public const float PARALLAX_RATE = 0.1f;

        /// <summary>
        /// 少数値を第 n 位にまとめる
        /// </summary>
        public const int NUMBER_DIGITS = 3;

        /// <summary>
        /// ジャンプの減速率
        /// </summary>
        public const float DECELERATION_RATE = 0.5f;

        /// <summary>
        /// 接地判定の距離
        /// </summary>
        public const float GROUND_DISTANCE = 0.01f;
        
        /// <summary>
        /// 初期値からのズレ判定距離
        /// </summary>
        public const float INITIAL_DIFFERENCE = 0.01f;

        /// <summary>
        /// 設置判定のレイを飛ばす距離
        /// </summary>
        public const float GROUND_RAY_DISTANCE = 1.0f;

        /// <summary>
        /// 表示する初期値
        /// </summary>
        public const int INITIAL_VALUE = 100;

        /// <summary>
        /// 少数値を % 値に変換
        /// </summary>
        public const int ONE_HUNDRED = 100;

        /// <summary>
        /// 準備テキスト
        /// </summary>
        public const string READY_MESSAGE = "Ready...";

        /// <summary>
        /// 開始テキスト
        /// </summary>
        public const string START_MESSAGE = "GO!!";

        /// <summary>
        /// 画面外判定の値 X
        /// </summary>
        public const float BORDERLINE = -4.0f;
        /// <summary>
        /// 画面外判定の値 Y
        /// </summary>
        public const float UNDERLINE = -2.5f;
    }
}