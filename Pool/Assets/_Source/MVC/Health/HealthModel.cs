using System;
using UnityEngine;

namespace MVC.Health
{
    public class HealthModel
    {
        public float MaxHealth { get; private set; }
        public float Health { get; private set; }

        public event Action<float> OnHealthChange;
        public event Action OnDeath;

        public HealthModel(float maxHealth)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
        }
        
        public void Reset(float maxHealth)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            OnHealthChange?.Invoke(Health);
        }

        public void ChangeHealth(float amount)
        {
            if (Health <= 0f) return;
            Health = Mathf.Clamp(Health + amount, 0f, MaxHealth);
            OnHealthChange?.Invoke(Health);
            if (Health <= 0f) OnDeath?.Invoke();
        }
    }
}