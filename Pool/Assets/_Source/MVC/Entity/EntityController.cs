using System;
using Strategy;

namespace MVC.Entity
{
    public abstract class EntityController : IDamageable, IDisposable
    {
        private readonly EntityModel _model;
        private readonly EntityView _view;

        public bool IsAlive => _model.IsAlive;

        protected EntityController(EntityModel model, EntityView view)
        {
            _model = model;
            _view = view;
            Init();
        }

        protected virtual void Init()
        {
            _model.Health.OnHealthChange += OnHealthChanged;
            _model.Health.OnDeath += OnDeath;
            _view.DrawState(_model.IsAlive);
            UpdateViewColor(_model.Health.Health);
        }

        protected virtual void OnHealthChanged(float health) => UpdateViewColor(health);

        private void UpdateViewColor(float currentHealth)
        {
            if (_model.Health.MaxHealth <= 0f) return;
            _view.UpdateHealthColor(currentHealth / _model.Health.MaxHealth);
        }

        protected virtual void OnDeath()
        {
            _model.SetAlive(false);
            _view.DrawState(false);
        }

        public virtual void TakeDamage(float amount) => _model.TakeDamage(amount);

        public virtual void Dispose()
        {
            _model.Health.OnHealthChange -= OnHealthChanged;
            _model.Health.OnDeath -= OnDeath;
        }
    }
}