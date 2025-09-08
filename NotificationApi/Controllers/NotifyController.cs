using Microsoft.AspNetCore.Mvc;
using NotificationApi.Services;

namespace NotificationApi.Controllers;

[ApiController]
[Route("[controller]")]
public class NotifyController : ControllerBase
{
    private readonly EmailNotifier _email;
    private readonly SmsNotifier _sms;

    // Constructor injection
    public NotifyController(EmailNotifier email, SmsNotifier sms)
    {
        _email = email;
        _sms = sms;
    }

    [HttpPost("{type}")]
    public IActionResult SendNotification(string type, [FromBody] string user)
    {
        string message = "Welcome to Dependency Injection Demo!";

        return type.ToLower() switch
        {
            "email" => Ok(_email.Notify(user, message)),
            "sms" => Ok(_sms.Notify(user, message)),
            _ => BadRequest("Unknown type. Use 'email' or 'sms'.")
        };
    }
}
