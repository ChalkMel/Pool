using UnityEngine;

namespace Template
{
    public class Enemy2 : AEnemyBase
    {
        [SerializeField] private float attackCooldown = 1.5f;
        private float _nextAttackTime;

        private void Update()
        {
            if (Time.time >= _nextAttackTime)
            {
                TemplateMethod();
                _nextAttackTime = Time.time + attackCooldown;
            }
        }

        protected override void Attacking()
        {
            animator.SetTrigger(Attack);
            
            if (BulletPool.TryGet(out Bullet bullet))
            {
                bullet.transform.position = transform.position - Vector3.right;
                bullet.transform.up = Vector3.left;
                bullet.Activate();
                bullet.Launch(Vector3.left);
                bullet.SetOwner(Bullet.Team.Enemy);
            }
        }
    }
}