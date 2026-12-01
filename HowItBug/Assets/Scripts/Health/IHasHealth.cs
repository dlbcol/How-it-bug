public interface IHasHealth
{
    string Name { get; }
    float MaxHealth { get; }
    Health Health { get; }
}
