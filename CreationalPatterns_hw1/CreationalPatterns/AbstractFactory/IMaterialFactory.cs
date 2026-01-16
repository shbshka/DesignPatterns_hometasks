namespace CreationalPatterns.AbstractFactory
{
    public interface IMaterialFactory
    {
        IFloor CreateFloor();
        IWall CreateWall();
    }
}
