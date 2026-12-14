
using System;
using MVC.Health;
using Pool;
using Strategy;
using UnityEngine;

namespace Template
{
    public abstract class AEnemyBase : MonoBehaviour, IPoolableItem, IDamageable
    {
        [Header("Base")]
        [SerializeField] protected Animator animator;

        [Header("Health")]
        [SerializeField] protected EnemyHealthView healthView;
        [SerializeField] protected float maxHealth = 30f;

        protected const string IDLE = "Idle_enemy";
        protected static readonly int Attack = Animator.StringToHash("Attack");

        private Action _returnToPool;
        protected IObjectPool<Bullet> BulletPool;

        protected HealthModel HealthModel;
        protected HealthController HealthController;

        public event Action<AEnemyBase> OnDeath;

        public bool IsAlive => HealthModel != null && HealthModel.Health > 0f;

        protected abstract void Attacking();
        protected virtual void Idling() { }

        protected void TemplateMethod()
        {
            if (!IsAlive) return;
            Attacking();
            Idling();
        }

        public void Initialize(IObjectPool<Bullet> bulletPool)
        {
            BulletPool = bulletPool;

            HealthModel = new HealthModel(maxHealth);
            HealthController = new HealthController(HealthModel, healthView);
            HealthModel.OnDeath += Die;
        }

        public void SetCallback(Action callback) => _returnToPool = callback;

        public virtual void Activate()
        {
            gameObject.SetActive(true);
            HealthModel.Reset(maxHealth);
            OnSpawn();
        }

        public void Deactivate()
        {
            gameObject.SetActive(false);
            _returnToPool?.Invoke();
        }

        protected virtual void OnSpawn() { }

        public void TakeDamage(float amount)
        {
            if (!IsAlive) return;
            HealthModel.ChangeHealth(-amount);
        }

        private void Die()
        {
            OnDeath?.Invoke(this);
            Deactivate();
        }
    }
}