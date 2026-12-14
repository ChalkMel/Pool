using MVC.Player;
using Strategy;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputListener : MonoBehaviour
    {
        private InputSystem_Actions _actions;
        private PlayerController _player;
        private AttackPerformer _attackPerformer;

        private void Awake() => _actions = new InputSystem_Actions();

        public void Initialize(PlayerController player, AttackPerformer attackPerformer)
        {
            _player = player;
            _attackPerformer = attackPerformer;
        }

        private void OnEnable()
        {
            _actions.Player.Attack.performed += OnAttackPerformed;
            _actions.Enable();
        }

        private void OnDisable()
        {
            _actions.Player.Attack.performed -= OnAttackPerformed;
            _actions.Disable();
        }

        private void Update()
        {
            if (_player == null) return;
            Vector2 move = _actions.Player.Move.ReadValue<Vector2>();
            _player.Move(move);
        }

        private void OnAttackPerformed(InputAction.CallbackContext _)
            => _attackPerformer?.PerformCurrentAttack();
    }
}