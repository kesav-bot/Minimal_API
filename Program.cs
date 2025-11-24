var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET API
app.MapGet("/", () => "Hello from Minimal API!");

// GET with parameter
app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

// POST API
app.MapPost("/add", (Numbers nums) => nums.A + nums.B);

app.Run();

public record Numbers(int A, int B);
