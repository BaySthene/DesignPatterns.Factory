namespace DesignPatterns.Factory.Domain.Notifications
{
    public sealed class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[SMS] {message}");
        }
    }
}
