using UnityEngine;

namespace Template
{
    public class Enemy3 : AEnemyBase
    {

        protected override void Attacking()
        {
            animator.SetTrigger(Attack);
        }

        protected override void Idling()
        {
            animator.Play(IDLE);
        }
        
        public void SyncAttack()
        {
            Attacking();
        }

        public void SyncIdle()
        {
            Idling();
        }
    }
}