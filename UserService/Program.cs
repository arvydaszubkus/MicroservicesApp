var builder = WebApplication.CreateBuilder(args);

// run on HTTP localhost:5001 for easier local dev
builder.WebHost.UseUrls("http://localhost:5001");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();
app.Run();