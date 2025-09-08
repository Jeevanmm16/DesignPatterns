using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dependency
{
    public class EmailNotification : INotificationService
    {
        public string Name
        {
            get { return "Email"; }
        }

        public void Send(string message)
        {
            Console.WriteLine("Email sent successfully!");
        }
    }
}
