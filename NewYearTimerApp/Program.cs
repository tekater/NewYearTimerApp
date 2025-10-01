var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "server is running!");
app.MapGet("/ping", () => "pong");

app.MapGet("/days", () =>
{
    DateTime now = DateTime.UtcNow;
    DateTime newYear = new DateTime(now.Year + 1, 1, 1);
    return $"Remained {Math.Floor((newYear - now).TotalDays)} days to new year";
});

app.Run();
