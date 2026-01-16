namespace Patterns.Composite
{
    public class FileItem : IFileSystemItem
    {
        public string Name { get; }
        private readonly long _sizeBytes;

        public FileItem(string name, long sizeBytes)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            _sizeBytes = sizeBytes;
        }

        public long GetSize() => _sizeBytes;
        public void Print(string indent = "")
        {
            Console.WriteLine($"{indent}└── {Name} ({_sizeBytes} bytes)");
        }
    }
}
