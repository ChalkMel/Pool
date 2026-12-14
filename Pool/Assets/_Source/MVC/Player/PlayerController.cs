using MVC.Entity;
using UnityEngine;

namespace MVC.Player
{
    public class PlayerController : EntityController
    {
        private readonly PlayerModel _model;
        private readonly PlayerView _view;

        public Transform FirePoint => _view.FirePoint;

        public PlayerController(PlayerModel model, PlayerView view) : base(model, view)
        {
            _model = model;
            _view = view;
        }

        public void Move(Vector2 direction)
        {
            if (!_model.IsAlive) return;
            _model.SetMoveDirection(direction);
            _view.Move(_model.MoveDirection);
        }

        public void PerformDash(Vector2 direction, float force, float duration)
        {
            if (!_model.IsAlive) return;
            _view.PerformDash(direction, force, duration);
        }
    }
}