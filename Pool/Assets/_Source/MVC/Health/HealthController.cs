using System;

namespace MVC.Health
{
    public class HealthController : IDisposable
    {
        private readonly HealthModel _model;
        private readonly HealthView _view;

        public HealthController(HealthModel model, HealthView view)
        {
            _model = model;
            _view = view;
            if (_view == null) return;

            _model.OnHealthChange += OnHealthChange;
            _view.DrawHealth(_model.Health, _model.MaxHealth);
        }

        private void OnHealthChange(float health)
        {
            if (_view != null) _view.DrawHealth(health, _model.MaxHealth);
        }

        public void Dispose()
        {
            if (_view != null) _model.OnHealthChange -= OnHealthChange;
        }
    }
}