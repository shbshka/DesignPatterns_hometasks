namespace Task2.Iterator
{
    public interface IIterableCart
    {
        IProductIterator<string> CreateIterator();
    }
}
