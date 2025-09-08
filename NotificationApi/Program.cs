using NotificationApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register our services with DI
builder.Services.AddScoped<EmailNotifier>();
builder.Services.AddScoped<SmsNotifier>();

// Add minimal MVC support for controllers
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
