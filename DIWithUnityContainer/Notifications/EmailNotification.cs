using System;

namespace DIWithUnityContainer.Notifications
{
    public class EmailNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent successfully!");
            Console.WriteLine($"Message: {message}");
        }
    }
}
