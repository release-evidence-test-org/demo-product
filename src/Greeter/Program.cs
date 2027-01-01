using Greeter;

var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", (string? name) => Results.Text(Greeting.For(name), "application/json"));
app.Run();
