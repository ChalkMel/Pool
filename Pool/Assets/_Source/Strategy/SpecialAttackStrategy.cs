using Input;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Serialization;

namespace Strategy
{
    [CreateAssetMenu(menuName = "Attacks/Special Attack")]
    public class SpecialAttackStrategy : AttackStrategyBase
    {
        [SerializeField] private float dashForce = 25f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float damage = 25f;
        [SerializeField] private float offset = 1.5f;
        [SerializeField] private float hitRadius = 1.5f;
        [SerializeField] private LayerMask enemyLayer;

        [Header("Visual")] 
        [SerializeField] private float rayLenght = 3f;

        public override void Perform(AttackContext context)
        {
            context.Animator.SetTrigger(TriggerHash);
            
            if (context.TryGetComponent(out PlayerController playerController))
            {
                Vector2 dashDirection = context.transform.up;
                playerController.PerformDash(dashDirection, dashForce, dashDuration);
            }
            
            
            Vector2 hitCenter = (Vector2)context.FirePoint.position + (Vector2)context.transform.up * offset;
        
            var hits = Physics2D.OverlapCircleAll(hitCenter, hitRadius, enemyLayer);
            foreach (var h in hits)
            {
                if (h.TryGetComponent(out IDamageable dmg))
                    dmg.TakeDamage(damage);
            }
            
            AttackDebugDraw.Ray(context.FirePoint.position, context.transform.up, rayLenght, AccentColor);
            AttackDebugDraw.Circle(hitCenter, hitRadius, AccentColor);
        }
    }
}