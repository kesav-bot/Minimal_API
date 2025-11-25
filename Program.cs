var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// this is my Minimal API code 

app.MapGet("/", () => "Hello from Minimal API!");

app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

app.MapPost("/add", (Numbers nums) => nums.A + nums.B);

app.Run();

public record Numbers(int A, int B);
