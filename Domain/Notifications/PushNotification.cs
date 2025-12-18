namespace DesignPatterns.Factory.Domain.Notifications
{
    public sealed class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[PUSHNOTIFICATION] {message}");
        }
    }
}
