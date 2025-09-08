using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIWithUnityContainer.Notifications
{
    public interface INotificationService
    {
        void Send(string message);
    }
}
