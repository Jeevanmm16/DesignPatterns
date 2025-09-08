namespace NotificationApi.Services;

public class EmailNotifier : INotifier
{
    public string Notify(string user, string message)
    {
        return $"📧 Email sent to {user}: {message}";
    }
}
