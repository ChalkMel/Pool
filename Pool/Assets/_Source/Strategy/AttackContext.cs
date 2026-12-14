using Pool;
using UnityEngine;

namespace Strategy
{
    public class AttackContext : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform firePoint;

        private IObjectPool<Bullet> _bulletPool;
        private IAttackStrategy _strategy;

        public Animator Animator => animator;
        public Transform FirePoint => firePoint;
        public IObjectPool<Bullet> BulletPool => _bulletPool;

        public void Initialize(IObjectPool<Bullet> bulletPool) => _bulletPool = bulletPool;

        public void SetStrategy(IAttackStrategy strategy) => _strategy = strategy;

        public void PerformAttack()
        {
            if (_strategy == null) return;
            _strategy.Perform(this);
        }
    }
}