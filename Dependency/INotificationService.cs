using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dependency
{
    public interface INotificationService
    {
        string Name { get; }   // "Email" or "SMS"
        void Send(string message);
    }
}
