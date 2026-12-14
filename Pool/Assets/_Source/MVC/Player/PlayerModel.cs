using MVC.Entity;
using UnityEngine;

namespace MVC.Player
{
    public class PlayerModel : EntityModel
    {
        public Vector2 MoveDirection { get; private set; }

        public PlayerModel(float maxHealth) : base(maxHealth) { }

        public void SetMoveDirection(Vector2 direction) => MoveDirection = direction.normalized;
    }
}