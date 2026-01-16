namespace Patterns.Composite
{
    public interface IFileSystemItem
    {
        string Name { get; }

        long GetSize();
        void Print(string indent = "");
    }
}
