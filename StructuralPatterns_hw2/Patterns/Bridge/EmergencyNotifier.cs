namespace Patterns.Bridge
{
    public class EmergencyNotifier : Information
    {
        public EmergencyNotifier(INotifier notifier, string recipient) : base(notifier, recipient)
        {
        }

        public override void SendInformation(string link)
        {
            Notifier.SendInformation(Recipient, "Attention! Changes have been made to your account:", link);
        }
    }
}
