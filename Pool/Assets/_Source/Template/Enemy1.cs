namespace Template
{
    public class Enemy1 : AEnemyBase
    {
        protected override void Attacking()
        {
            animator.SetTrigger(Attack);
        }

        protected override void OnSpawn()
        {
            TemplateMethod();
        }
    }
}