namespace Task1
{
    public interface IShape
    {
        public void Accept(IVisitor visitor);
    }
}
