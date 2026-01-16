using Patterns.Applications;
using Patterns.Facade;

namespace DriverCode
{
    static class Program
    {
        static void Main(string[] args)
        {
            var facade = new AllPatternsFacade();

            Console.WriteLine($"EVERYTHING BELOW IS A FACADE EXAMPLE");
            facade.RunAll();

            Console.WriteLine($"========== PARTICULAR DEMO CALLED FROM A FACADE ==========");
            facade.RunOnly<BridgeDemo>();
        }
    }
}