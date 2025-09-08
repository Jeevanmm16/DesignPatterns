using System;

namespace DIWithUnityContainer.Notifications
{
    public class SmsNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent successfully!");
            Console.WriteLine($"Message: {message}");
        }
    }
}
