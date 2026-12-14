namespace Strategy
{
    public interface IAttackStrategy
    {
        void Perform(AttackContext context);
    }
}