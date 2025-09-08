namespace NotificationApi.Services
{
    public interface INotifier
    {
        string Notify(string user, string message);
    }
}
