using Patterns.Flyweight;

namespace Patterns.Applications
{
    public class FlyweightDemo : IApplication
    {
        private readonly List<MovingUnit> _units;
        public FlyweightDemo(IEnumerable<(string type, int x, int y)> unitData)
        {
            ArgumentNullException.ThrowIfNull(unitData);

            var factory = new UnitFactory();
            _units = [];

            foreach (var (type, x, y) in unitData)
            {
                var flyweight = factory.GetUnit(type);
                _units.Add(new MovingUnit(x, y, flyweight));
            }
        }
        public void Run()
        {
            foreach (var unit in _units)
            {
                unit.Render();
                unit.Move(2, 2);
                unit.Render();
            }
        }

        public override string ToString()
        {
            return "FLYWEIGHT";
        }
    }
}
