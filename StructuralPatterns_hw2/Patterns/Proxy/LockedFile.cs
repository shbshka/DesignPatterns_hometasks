namespace Patterns.Proxy
{
    public class LockedFile : IFile
    {
        private readonly string _content;

        public LockedFile(string content)
        {
            _content = content;
        }
        public void View()
        {
            Console.WriteLine(_content);
        }
    }
}
