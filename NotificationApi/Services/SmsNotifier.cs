namespace NotificationApi.Services;

public class SmsNotifier : INotifier
{
    public string Notify(string user, string message)
    {
        return $"📱 SMS sent to {user}: {message}";
    }
}
