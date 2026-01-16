using Patterns.Composite;

namespace Patterns.Applications
{
    public class CompositeDemo : IApplication
    {
        private readonly DirectoryItem _root;

        public CompositeDemo()
        {
            var root = new DirectoryItem("root");

            var docs = new DirectoryItem("docs");
            docs.Add(new FileItem("hometask_v2.docx", 27_658));
            docs.Add(new FileItem("file.txt", 800));

            var images = new DirectoryItem("images");
            images.Add(new FileItem("cat.png", 2_000_000));
            images.Add(new FileItem("dog.png", 1_000_000));

            root.Add(docs);
            root.Add(images);
            root.Add(new FileItem("ServerSetupGuide.md", 500));

            _root = root;
        }
        public void Run()
        {
            _root.Print();
            Console.WriteLine($"Total size of '{_root.Name}': {_root.GetSize()} bytes");
        }

        public override string ToString()
        {
            return "COMPOSITE";
        }
    }
}
