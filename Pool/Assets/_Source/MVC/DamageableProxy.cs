using Strategy;
using UnityEngine;

namespace MVC
{
    public class DamageableProxy : MonoBehaviour, IDamageable
    {
        private IDamageable _target;

        public void Initialize(IDamageable target) => _target = target;

        public void TakeDamage(float amount) => _target?.TakeDamage(amount);
    }
}