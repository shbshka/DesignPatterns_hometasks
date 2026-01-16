namespace Task2.Iterator
{
    public interface IProductIterator<out T>
    {
        void GetNext();
        bool HasMore();
        T Current();
    }
}
