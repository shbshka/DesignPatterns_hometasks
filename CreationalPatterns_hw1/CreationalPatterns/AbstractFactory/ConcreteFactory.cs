namespace CreationalPatterns.AbstractFactory
{
    public class ConcreteFactory : IMaterialFactory
    {
        public IFloor CreateFloor() => new ConcreteFloor();
        public IWall CreateWall() => new ConcreteWall();
    }
}
