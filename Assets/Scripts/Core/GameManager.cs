using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace KTC.Core
{
    /// <summary>
    /// ゲーム全体を司るクラス
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; } = null;

        [SerializeField] private Player.Player _player = null;
        [SerializeField] private float _firstWait = 0.5f;
        [SerializeField] private int _countDown = 1;
        [SerializeField, Min(1)] private float _maxMag = 3;
        [SerializeField] private float _addMagTime = 1;
        [SerializeField] private float _addMagValue = 0.01f;
        [SerializeField] private float _addScoreTime = 0.2f;

        [SerializeField] private Stage.StageManager _stageManager = null;

        private bool _isPlay = false;

        private float _mag = 1;

        private bool _isDead = false;


        //キャンセルトークン
        private CancellationTokenSource _myToken = null;
        private CancellationTokenSource _otherToken = null;
        private CancellationTokenSource _magToken = null;
        private CancellationTokenSource _scoreToken = null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            _myToken = new();
            _otherToken = new();
            _magToken = new();
            _scoreToken = new();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (!_stageManager)
            {
                Debug.LogError($"{gameObject.name} に StageManagerが未割当", this);
                enabled = false;
                return;
            }

            _isPlay = false;


            BeforeStartingAsync().Forget();
        }

        private void OnDisable()
        {
            if (!_player)
            {
                Debug.LogError($"{gameObject.name} に Player が未割当", this);
                enabled = false;
                return;
            }
            //イベントの追加
            _player.DeathEvent += DeathPlayer;

            //非同期処理の停止
            CancelToken(_otherToken);
            CancelToken(_myToken);
            CancelToken(_magToken);
            CancelToken(_scoreToken);

            //イベントの削除
            if (_player)
            {
                _player.DeathEvent -= DeathPlayer;
            }
        }

        private void OnDestroy()
        {
            //非同期処理の削除
            DeleteToken(_otherToken);
            DeleteToken(_myToken);
            DeleteToken(_magToken);
            DeleteToken(_scoreToken);

            Instance = null;
        }

        /// <summary>
        /// ゲームの開始前の処理
        /// </summary>
        /// <returns>Void</returns>
        async UniTaskVoid BeforeStartingAsync()
        {
            if (UI.UIManager.Instance)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_firstWait), cancellationToken: _myToken.Token);

                //Playerの ウォーミングアップ を再生後、ジャンプ可能にする
                await _player.PlayWarningUpAsync(_otherToken.Token);
                _player.EnableOperation();

                UI.UIManager.Instance.Message.NormalMessage(Common.Consts.READY_MESSAGE);

                await UniTask.Delay(TimeSpan.FromSeconds(_countDown), cancellationToken: _myToken.Token);

                UI.UIManager.Instance.Message.NormalMessage(Common.Consts.START_MESSAGE);

                _player.GameStart();
                _isPlay = true;
            }

            AddMagAsync().Forget();
            AddTimeScoreAsync().Forget();
        }

        private void Update()
        {
            if (!_isPlay) return;

            if (!_isDead)
            {
                _stageManager.UpdateStage(_mag);
            }
            else
            {

            }
        }

        /// <summary>
        /// ステージが動く倍率を _addMagTimme ごとに _addMagValue ずつ上げる
        /// </summary>
        async UniTaskVoid AddMagAsync()
        {
            //最大に到達するまでループ
            while (_mag < _maxMag)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_addMagTime), cancellationToken: _magToken.Token);

                _mag += _addMagValue;

                //少数値をまとめる
                _mag = (float)Math.Round(_mag, Common.Consts.NUMBER_DIGITS);
            }

            _magToken?.Dispose();
            _magToken = null;
        }

        /// <summary>
        /// Marks the player as dead.
        /// </summary>
        private void DeathPlayer()
        {
            _isDead = true;

            //非同期処理の停止
            CancelToken(_otherToken);
            CancelToken(_myToken);
            CancelToken(_magToken);
            CancelToken(_scoreToken);
        }

        async UniTask AddTimeScoreAsync()
        {
            while (!_isDead)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_addScoreTime), cancellationToken: _scoreToken.Token);
                ScoreManager.Instance.AddScore(1);
            }
        }

        /// <summary>
        /// 非同期処理の中止
        /// </summary>
        /// <param name="source">対象のソース</param>
        private void CancelToken(CancellationTokenSource source)
        {
            if (source != null && source.IsCancellationRequested)
            {
                source.Cancel();
            }
        }

        /// <summary>
        /// //非同期処理用ソース削除
        /// </summary>
        /// <param name="source">対象のソース</param>
        private void DeleteToken(CancellationTokenSource source)
        {
            if (source != null)
            {
                if (!source.IsCancellationRequested)
                {
                    source.Cancel();
                }
                source.Dispose();
                source = null;
            }
        }
    }

}
