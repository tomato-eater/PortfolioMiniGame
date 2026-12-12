using UnityEngine;
using UnityEngine.InputSystem;

namespace KTC.Core
{
    /// <summary>
    /// PlayerInput管理クラス
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public class InputManager : MonoBehaviour
    {
        /// <summary>
        /// 入力のインスタンス
        /// </summary>
        public static InputManager Instance { get; private set; } = null;

        [SerializeField, HideInInspector] private PlayerInput _playerInput = null;
        private InputAction _jumpAction = null;

        private void OnValidate()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _jumpAction = _playerInput.actions.FindAction("Jump", true);
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        /// <summary>
        /// ジャンプ入力を ? した : してない
        /// </summary>
        public bool IsJumpTrigger => _jumpAction.triggered;

        public bool IsJumpRelease => _jumpAction.WasReleasedThisFrame();
    }
}