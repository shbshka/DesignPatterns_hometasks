namespace Task3
{
    public interface IShapeObserver
    {
        public void ShapeAddedNotifier(IObservableShape shape);
        public void ShapeChangedNotifier(IObservableShape shape, string propertyName, object? oldValue, object? newValue);
    }
}
