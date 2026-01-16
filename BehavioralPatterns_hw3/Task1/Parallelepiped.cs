namespace Task1
{
    public class Parallelepiped : IShape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public bool IsDisplayed { get; set; } = false;

        public Parallelepiped(double a, double b, double c)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(a);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(b);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(c);

            A = a;
            B = b;
            C = c;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
