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
        [SerializeField, HideInInspector] private PlayerInput _playerInput = null;
        private InputAction _jumpAction = null;

        private void OnValidate()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Awake()
        {
            _jumpAction = _playerInput.actions["Jump"];
        }

        /// <summary>
        /// ジャンプ入力を ? した : してない
        /// </summary>
        public bool IsJumpTrigger => _jumpAction.triggered;

        public bool IsJumpRelease => _jumpAction.WasReleasedThisFrame();
    }
}