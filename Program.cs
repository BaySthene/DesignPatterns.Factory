

using DesignPatterns.Factory.Application.Services;
using DesignPatterns.Factory.Common.Enums;
using DesignPatterns.Factory.Domain.Notifications;
using DesignPatterns.Factory.Infrastructure.Factories;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddTransient<EmailNotification>();
services.AddTransient<SmsNotification>();
services.AddTransient<PushNotification>();

services.AddSingleton<NotificationFactory>();

services.AddTransient<NotificationSender>();

var provider = services.BuildServiceProvider();

var sender = provider.GetRequiredService<NotificationSender>();

sender.SendNotification(NotificationType.Email, "Send welcome mail to Muhammet");
sender.SendNotification(NotificationType.Sms, "Send welcome SMS to Muhammet");
sender.SendNotification(NotificationType.PushNotification, "Send welcome Push Notification to Muhammet");

Console.ReadLine();