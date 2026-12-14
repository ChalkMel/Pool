using Strategy;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputListener : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private AttackPerformer attackPerformer;

        private InputSystem_Actions _actions;

        private void Awake() => _actions = new InputSystem_Actions();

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
            Vector2 move = _actions.Player.Move.ReadValue<Vector2>();
            playerController.Move(move);
        }

        private void OnAttackPerformed(InputAction.CallbackContext _)
            => attackPerformer.PerformCurrentAttack();
    }
}