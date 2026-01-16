namespace CreationalPatterns.Builder
{
    public class Application
    {
        private readonly IAnimalBuilder _builder;
        private readonly ZooOwner _zooOwner;
        public Application(IAnimalBuilder builder)
        {
            _builder = builder;
            _zooOwner = new ZooOwner(builder);
        }

        public void AddAnimal()
        {
            _zooOwner.ConstructCarnivore();
            Console.WriteLine(_builder.Spawn());
            _zooOwner.ConstructHerbivore();
            Console.WriteLine(_builder.Spawn());
        }
    }
}
