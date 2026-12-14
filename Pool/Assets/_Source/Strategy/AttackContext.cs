using MVC.Player;
using Pool;
using UnityEngine;

namespace Strategy
{
    public class AttackContext : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private PlayerController _player;
        private IObjectPool<Bullet> _bulletPool;
        private IAttackStrategy _strategy;

        public Animator Animator => animator;
        public PlayerController Player => _player;
        public Transform FirePoint => _player?.FirePoint;
        public IObjectPool<Bullet> BulletPool => _bulletPool;

        public void Initialize(PlayerController player, IObjectPool<Bullet> bulletPool)
        {
            _player = player;
            _bulletPool = bulletPool;
        }

        public void SetStrategy(IAttackStrategy strategy) => _strategy = strategy;

        public void PerformAttack()
        {
            if (_strategy == null || _player == null || !_player.IsAlive) return;
            _strategy.Perform(this);
        }
    }
}