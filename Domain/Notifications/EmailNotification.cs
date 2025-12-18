namespace DesignPatterns.Factory.Domain.Notifications
{
    public sealed class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[EMAIL] {message}");
        }
    }
}
