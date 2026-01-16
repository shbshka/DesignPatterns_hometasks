namespace Patterns.Bridge
{
    public class WhatsAppNotifier : INotifier
    {
        public void SendInformation(string recipient, string message, string link)
        {
            Console.WriteLine($"=== {recipient} You have unread messages ===");
            Console.WriteLine($"{message}\n\n<<< {link} >>>\n");
        }
    }
}
