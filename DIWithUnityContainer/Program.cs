using DIWithUnityContainer.Notifications;
using Microsoft.Practices.Unity.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Resolution;

namespace DIWithUnityContainer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IUnityContainer container = new UnityContainer();
            container.LoadConfiguration();

            Console.Write("Enter notification type Email or SMS: ");
            string type = Console.ReadLine();

            MessageSender sender = null;

            if (type.Equals("SMS", StringComparison.OrdinalIgnoreCase))
            {
                sender = container.Resolve<MessageSender>(
                    new ParameterOverride("service", container.Resolve<INotificationService>("sms")));
            }
            else if (type.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                sender = container.Resolve<MessageSender>();
            }
            else
            {
                Console.WriteLine(" Invalid type. Please enter 'Email' or 'SMS'.");
                return;
            }


            Console.Write("Enter your message: ");
            string message = Console.ReadLine();

            sender.Send(message);

            Console.ReadKey();
        }
    }
}
