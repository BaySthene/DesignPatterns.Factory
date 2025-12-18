using DesignPatterns.Factory.Infrastructure.Factories;

namespace DesignPatterns.Factory.Application.Services
{
    public sealed class NotificationSender(NotificationFactory notificationFactory)
    {
        public void SendNotification(Common.Enums.NotificationType notificationType, string message)
        {
            var notification = notificationFactory.CreateNotification(notificationType);
            notification.Send(message);
        }
    }
}
