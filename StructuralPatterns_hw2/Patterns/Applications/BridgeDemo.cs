using Patterns.Bridge;

namespace Patterns.Applications
{
    public class BridgeDemo : IApplication
    {
        public delegate Information NotifierFactory(INotifier notifier, string recipient);
        private readonly string[] _recipients;
        private readonly string _link;

        public BridgeDemo(string[] recipients, string link)
        {
            _recipients = recipients ?? throw new ArgumentNullException(nameof(recipients));
            _link = link ?? throw new ArgumentNullException(nameof(link));
        }

        public void Run()
        {
            var notifierFactories = new List<NotifierFactory>
            {
                (notifier, recipient) => new AdNotifier(notifier, recipient),
                (notifier, recipient) => new EmergencyNotifier(notifier, recipient),
            };

            foreach (var recipient in _recipients)
            {
                INotifier notifier;

                if (recipient.Contains('@'))
                {
                    notifier = new EmailNotifier();
                }
                else
                {
                    notifier = new WhatsAppNotifier();
                }

                foreach (var nf in notifierFactories)
                {
                    var spam = nf(notifier, recipient);
                    spam.SendInformation(_link);
                }
            }
        }

        public override string ToString()
        {
            return "BRIDGE";
        }
    }
}
