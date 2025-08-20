var builder = WebApplication.CreateBuilder(args);

// run on HTTP localhost:5002 for easier local dev
builder.WebHost.UseUrls("http://localhost:5002");

// Configure an HttpClient named "UserService" whose base URL can be overridden
builder.Services.AddHttpClient("UserService", client =>
{
    var baseUrl = builder.Configuration["UserServiceBaseUrl"] ?? "http://localhost:5001";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();
app.Run();