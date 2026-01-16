namespace CreationalPatterns.Prototype
{
    internal interface IPrototype<out T>
    {
        T Clone();
    }
}
