namespace Task1
{
    public class VolumeVisitor : IVisitor
    {
        public double Volume { get; set; }
        public VolumeVisitor() { }

        public void Visit(Cube cube)
        {
            Volume = Math.Pow(cube.A, 3);
        }

        public void Visit(Parallelepiped parallelepiped)
        {
            Volume = parallelepiped.A * parallelepiped.B * parallelepiped.C;
        }

        public void Visit(Sphere sphere)
        {
            Volume = (4.0 / 3.0) * Math.PI * Math.Pow(sphere.R, 3);
        }

        public void Visit(Torus torus)
        {
            Volume = 2 * Math.PI * Math.PI * torus.RFull * torus.RTube * torus.RTube;
        }
    }
}
