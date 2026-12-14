using System;
using System.Collections;
using Pool;
using Strategy;
using UnityEngine;

namespace Template
{
    public abstract class AEnemyBase : MonoBehaviour, IPoolableItem, IDamageable
    {
        [Header("Base")]
        [SerializeField] protected Animator animator;
        [SerializeField] protected SpriteRenderer spriteRenderer;
    
        [Header("Health")]
        [SerializeField] protected float maxHealth = 30f;
        private float _currentHealth;
        private Coroutine _flashCoroutine;
        protected const string IDLE = "Idle_enemy";
        protected static readonly int Attack = Animator.StringToHash("Attack");
    
        private Action _returnToPool;
        protected IObjectPool<Bullet> BulletPool;
    
        public event Action<AEnemyBase> OnDeath;

        public bool IsAlive => _currentHealth > 0;
    
        protected abstract void Attacking(); 
        protected virtual void Idling(){ }

        protected void TemplateMethod()
        {
            if (!IsAlive) return;
            Attacking();
            Idling();
        }

        public void Initialize(IObjectPool<Bullet> bulletPool)
        {
            BulletPool = bulletPool;
        }
    
        public void SetCallback(Action callback) => _returnToPool = callback;
    
        public virtual void Activate() 
        { 
            gameObject.SetActive(true); 
        
            _currentHealth = maxHealth;
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
        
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

            _currentHealth -= amount;
        
            if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
            _flashCoroutine = StartCoroutine(FlashRoutine());

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        private IEnumerator FlashRoutine()
        {
            if (spriteRenderer == null) yield break;

            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = Color.white;
            _flashCoroutine = null;
        }

        private void Die()
        {
            Debug.Log($"{name} died");
            OnDeath?.Invoke(this);
            Deactivate(); 
        }
    }
}