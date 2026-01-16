namespace Task3
{
    public interface IObservableShape
    {
        string Class { get; }
        void Subscribe(IShapeObserver observer);
        void Unsubscribe();
    }
}
