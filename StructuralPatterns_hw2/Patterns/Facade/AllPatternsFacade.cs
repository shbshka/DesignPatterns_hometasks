using Patterns.Adapter;
using Patterns.Applications;
using Patterns.Decorator;

namespace Patterns.Facade
{
    public class AllPatternsFacade
    {
        private readonly List<IApplication> _apps = [];

        public AllPatternsFacade()
        {
            IPoint3D point3D = new Point3D(0.1, 2.2, 9.0);
            IPoint3D point2D = new PointToPoint3DAdapter(new Point(3.5, 2.4));
            _apps.Add(new AdapterDemo([point2D, point3D]));

            var recipients = new string[] { "+1234567", "example@gmail.com" };
            _apps.Add(new BridgeDemo(recipients, "https://google.com"));

            _apps.Add(new CompositeDemo());
            _apps.Add(new DecoratorDemo(new ConcretePlayer("Player")));

            var unitData = new (string type, int x, int y)[]
            {
            ("Archer", 0, 0),
            ("Knight", 10, -1),
            };
            _apps.Add(new FlyweightDemo(unitData));

            _apps.Add(new ProxyDemo());
        }

        public void RunOnly<TDemo>() where TDemo : IApplication
        {
           RunApps(_apps.Where(a => a is TDemo));
        }

        public void RunAll()
        {
            RunApps(_apps);
        }

        private static void RunApps(IEnumerable<IApplication> apps)
        {
            foreach (var app in apps)
            {
                Console.WriteLine($"\n========== {app} EXAMPLE ==========\n");
                app.Run();
            }
        }
    }
}
