namespace CreationalPatterns.AbstractFactory
{
    public class Application
    {
        private readonly IWall _wall;
        private readonly IFloor _floor;

        public Application(IMaterialFactory factory)
        {
            _wall = factory.CreateWall();
            _floor = factory.CreateFloor();
        }

        public void AddMaterial()
        {
            Console.WriteLine(_wall.AddPart());
            Console.WriteLine(_floor.AddPart());
        }
    }
}
