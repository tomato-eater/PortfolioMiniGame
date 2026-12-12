using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace KTC.Player
{
    /// <summary>
    /// Player の挙動を司るクラス
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(Rigidbody2D))]
    public class Player : MonoBehaviour
    {

        private static readonly string WARMINGUP_HASH = "Emotion.Warmingup";
        private static readonly int SPEED_HASH = Animator.StringToHash("Speed");
        private static readonly int GROUNDDISTANCE_HASH = Animator.StringToHash("GroundDistance");
        private static readonly int FALL_HASH = Animator.StringToHash("FallSpeed");


        [SerializeField] private LayerMask _groundMask = default;
        [SerializeField] private float _defaultPositionX = -1.8f;
        [SerializeField, Range(0.1f, 5.25f)] private float _jumpPower = 5;
        [SerializeField] private float _returnSpeed = 0.5f;

        [SerializeField] private AnimatorOverrideController _warmingAnimator = null;
        [SerializeField] private AnimatorOverrideController _runAnimator = null;

        [SerializeField, HideInInspector] private Animator _animator = null;
        [SerializeField, HideInInspector] private SpriteRenderer _spriteRenderer = null;
        [SerializeField, HideInInspector] private Rigidbody2D _rigidbody2D = null;

        private bool _canAirJump = true;

        private bool _enableOperation = false;
        private bool _isPlay = false;
        
        //ジャンプボタンを押した
        private bool _isJumpTrigger = false;
        //ジャンプボタンを離した
        private bool _isJumpRelease = false;

        /// <summary>
        /// 死んだことを伝えるイベント
        /// </summary>
        internal event Action DeathEvent = null;

        private void OnValidate()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            //入力が有効かの確認
            if (!Core.InputManager.Instance)
            {
                Debug.LogError("InputManager が生成されていない");
                return;
            }
            _enableOperation = false;
            _isPlay = false;

            if(_warmingAnimator == null || _runAnimator == null)
            {
                Debug.LogError($"{gameObject.name} で アニメーターの設定ができていない");
                return;
            }

            _animator.runtimeAnimatorController = _warmingAnimator;
        }

        /// <summary>
        /// 開始前に再生する
        /// </summary>
        public async UniTask PlayWarningUpAsync(CancellationToken token)
        {
            _animator.Play(WARMINGUP_HASH);

            await UniTask.Yield(cancellationToken: token);

            await UniTask.WaitUntil(() =>
            {
                AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
                return info.IsName(WARMINGUP_HASH) && info.normalizedTime >= 1.0f;
            }, cancellationToken: token);
        }

        /// <summary>
        /// Playerの操作を可能にする(ジャンプができるようになる)
        /// </summary>
        public void EnableOperation()
        {
            _animator.runtimeAnimatorController = _runAnimator;
            _enableOperation = true;
        }

        /// <summary>
        /// ゲーム開始
        /// </summary>
        public void GameStart() => _isPlay = true;

        // Update is called once per frame
        void Update()
        {
            if (!_enableOperation || !Core.InputManager.Instance) return;

            //ジャンプ入力状況
            if (Core.InputManager.Instance.IsJumpTrigger)
            {
                _isJumpTrigger = true;
            }
            if (Core.InputManager.Instance.IsJumpRelease)
            {
                _isJumpRelease = true;
            }

            Vector3 currentPosition = transform.position;

            //床との距離を取得
            float groundDistance = GroundDistance(currentPosition);
  
            //アニメーションの再生
            _animator.SetFloat(GROUNDDISTANCE_HASH, groundDistance);
            _animator.SetFloat(FALL_HASH, _rigidbody2D.linearVelocity.y);
            _animator.SetFloat(SPEED_HASH, _isPlay ? 1.0f : 0.0f);

            //死亡確認
            if(currentPosition.x <= Common.Consts.BORDERLINE || currentPosition.y <= Common.Consts.UNDERLINE)
            {
                DeathEvent?.Invoke();
                gameObject.SetActive(false);
                enabled = false;
            }
        }


        private void FixedUpdate()
        {
            if (!Core.InputManager.Instance || !_enableOperation)
            {
                return;
            }

            Vector3 currentPosition = transform.position;
            float groundDistance = GroundDistance(transform.position);
            bool canJump = groundDistance <= Common.Consts.GROUND_DISTANCE;
            if (canJump)
            {
                _canAirJump = true;
            }

            //今の速度を取得・変更
            Vector2 velocity = _rigidbody2D.linearVelocity;

            //高さ
            if (_isJumpTrigger)
            {
                if (JumpJudge(canJump))
                {
                    velocity.y = _jumpPower;
                }
                _isJumpTrigger = false; // 処理したらリセット
            }
            else if (_isJumpRelease)
            {
                if (velocity.y >= 0)
                {
                    velocity.y *= Common.Consts.DECELERATION_RATE;
                }
                _isJumpRelease = false; // 処理したらリセット
            }

            //横
            if (Mathf.Abs(currentPosition.x - _defaultPositionX) >= Common.Consts.INITIAL_DIFFERENCE && groundDistance <= Common.Consts.GROUND_DISTANCE)
            {
                velocity.x = (currentPosition.x < _defaultPositionX ? _returnSpeed : -_returnSpeed);
            }
            else
            {
                velocity.x = 0;
            }

            //速度を更新
            _rigidbody2D.linearVelocity = velocity;
        }

        /// <summary>
        /// 地面との距離
        /// </summary>
        /// <param name="currentPosition">現在地</param>
        /// <returns>地面との距離</returns>
        private float GroundDistance(Vector2 currentPosition)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPosition, Vector2.down, Common.Consts.GROUND_RAY_DISTANCE, _groundMask);
            return hit ? hit.distance : float.MaxValue;
        }

        /// <summary>
        /// ジャンプの判定
        /// </summary>
        /// <param name="canJump">地面に設置しているかの判断</param>
        /// <returns>ジャンプ出来ま ? す :　せん</returns>
        private bool JumpJudge(bool canJump)
        {
            //接地している
            if (canJump)
            {
                return true;
            }
            //空中だが飛べる
            else if (_canAirJump)
            {
                _canAirJump = false;
                return true;
            }
            //飛べない
            return false;
        }

    }
}