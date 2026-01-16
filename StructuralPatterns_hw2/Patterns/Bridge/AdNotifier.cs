namespace Patterns.Bridge
{
    public class AdNotifier : Information
    {
        public AdNotifier(INotifier notifier, string recipient) 
            : base(notifier, recipient) { }

        public override void SendInformation(string link)
        {
            Notifier.SendInformation(Recipient, "Check out this offer:", link);
        }
    }
}
