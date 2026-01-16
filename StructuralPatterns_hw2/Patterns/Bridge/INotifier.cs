namespace Patterns.Bridge
{
    public interface INotifier
    {
        void SendInformation(string recipient, string message, string link);
    }
}
