using Patterns.Proxy;

namespace Patterns.Applications
{
    public class ProxyDemo : IApplication
    {
        public void Run()
        {
            var lockedFile = new LockedFile("Locked file content");
            var admin = new FileProxy(lockedFile, "Admin");
            var you = new FileProxy(lockedFile, "User");

            Console.WriteLine("Administrator view:");
            admin.View();
            Console.WriteLine("User view:");
            you.View();
        }

        public override string ToString()
        {
            return "PROXY";
        }
    }
}
