namespace CreationalPatterns.AbstractFactory
{
    public class BrickFactory : IMaterialFactory
    {
        public IFloor CreateFloor() => new BrickFloor();
        public IWall CreateWall() => new BrickWall();
    }
}
