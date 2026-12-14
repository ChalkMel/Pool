using UnityEngine;

namespace Strategy
{
    [CreateAssetMenu(menuName = "Attacks/Melee Attack")]
    public class MeleeAttackStrategy : AttackStrategyBase
    {
        [SerializeField] private float radius = 1.5f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private LayerMask enemyLayer;

        public override void Perform(AttackContext context)
        {
            context.Animator.SetTrigger(TriggerHash);

            Vector2 dir = context.transform.up;
            Vector2 hitCenter = context.FirePoint.position;
            var hits = Physics2D.OverlapCircleAll(hitCenter, radius, enemyLayer);
            foreach (var h in hits)
                if (h.TryGetComponent(out IDamageable dmg))
                    dmg.TakeDamage(damage);

            AttackDebugDraw.Circle(hitCenter, radius, AccentColor);
        }
    }
}