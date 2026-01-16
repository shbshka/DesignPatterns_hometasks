namespace CreationalPatterns.FactoryMethod
{
    public class Application
    {
        private readonly Creator _creator;

        public Application(Creator creator)
        {
            _creator = creator;
        }

        public void Work()
        {
            Console.WriteLine(_creator.StartWorking());
        }
    }
}
