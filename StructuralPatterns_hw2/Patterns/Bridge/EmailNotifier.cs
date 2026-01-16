namespace Patterns.Bridge
{
    public class EmailNotifier : INotifier
    {
        public void SendInformation(string recipient, string message, string link)
        {
            Console.WriteLine("=== NEW EMAIL===");
            Console.WriteLine($"to: {recipient}\nbody:\n{message}\n\n<<< {link} >>>\n");
        }
    }
}
