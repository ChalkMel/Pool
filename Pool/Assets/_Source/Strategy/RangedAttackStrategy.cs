using UnityEngine;
using UnityEngine.InputSystem;

namespace Strategy
{
    [CreateAssetMenu(menuName = "Attacks/Ranged Attack")]
    public class RangedAttackStrategy : AttackStrategyBase
    {
        [Header("Visual")] 
        [SerializeField] private float rayLenght = 12;

        public override void Perform(AttackContext context)
        {
            context.Animator.SetTrigger(TriggerHash);

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mouseWorld.z = 0f;
            Vector2 dir = ((Vector2)mouseWorld - (Vector2)context.FirePoint.position).normalized;

            if (context.BulletPool.TryGet(out Bullet bullet))
            {
                bullet.transform.SetPositionAndRotation(context.FirePoint.position, Quaternion.identity);
                bullet.transform.up = dir;
                bullet.Activate();
                bullet.Launch(dir);
                bullet.SetOwner(Bullet.Team.Player);
                AttackDebugDraw.Ray(context.FirePoint.position, dir, rayLenght, AccentColor);
            }
        }
    }
}