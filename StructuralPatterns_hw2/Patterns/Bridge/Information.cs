namespace Patterns.Bridge
{
    public abstract class Information
    {
        protected INotifier Notifier { get; private set; }
        public string Recipient { get; set; } = String.Empty;

        protected Information(INotifier notifier, string recipient)
        {
            Notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
            Recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        }

        public abstract void SendInformation(string link);
    }
}
