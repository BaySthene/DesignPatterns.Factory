using DesignPatterns.Factory.Domain.Notifications;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Factory.Infrastructure.Factories
{
    public sealed class NotificationFactory(IServiceProvider serviceProvider)
    {
        public INotification CreateNotification(Common.Enums.NotificationType notificationType)
        {
            return notificationType switch
            {
                Common.Enums.NotificationType.Email => serviceProvider.GetRequiredService<EmailNotification>(),
                Common.Enums.NotificationType.Sms => serviceProvider.GetRequiredService<SmsNotification>(),
                Common.Enums.NotificationType.PushNotification => serviceProvider.GetRequiredService<PushNotification>(),
                _ => throw new NotSupportedException($"Notification type '{notificationType}' is not supported.")
            };
        }
    }
}
