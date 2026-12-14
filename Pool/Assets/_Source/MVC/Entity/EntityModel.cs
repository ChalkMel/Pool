using MVC.Health;
using Strategy;

namespace MVC.Entity
{
    public abstract class EntityModel : IDamageable
    {
        public HealthModel Health { get; }
        public bool IsAlive { get; private set; }

        protected EntityModel(float maxHealth, bool isAlive = true)
        {
            IsAlive = isAlive;
            Health = new HealthModel(maxHealth);
        }

        public void SetAlive(bool isAlive) => IsAlive = isAlive;

        public virtual void TakeDamage(float amount)
        {
            if (!IsAlive) return;
            Health.ChangeHealth(-amount);
        }
    }
}