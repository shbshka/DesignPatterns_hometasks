namespace Patterns.Decorator
{
    public interface IPlayer
    {
        string Name { get; }
        int AttackDamage { get; }
        int BreatheUnderwaterSeconds { get; }

        void DisplayStats();
    }
}
