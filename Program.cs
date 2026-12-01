using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<UserStore>();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    try { await next(context); }
    finally
    {
        app.Logger.LogInformation("{Method} {Path} {StatusCode}: {Elapsed} ms", context.Request.Method,
            context.Request.Path, context.Response.StatusCode, timer.ElapsedMilliseconds);
    }
});
app.UseExceptionHandler();
app.MapGet("/", () => "User Management API");
app.MapGet("/users", (UserStore store) => Results.Ok(store.Users.Values.OrderBy(u => u.Id).ToArray()));
app.MapGet("/users/{id:int}", (int id, UserStore store) =>
    store.Users.TryGetValue(id, out var user) ? Results.Ok(user) : Results.NotFound());
app.MapPost("/users", (UserInput input, UserStore store) =>
{
    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    var user = new User(store.NextId(), input.Name!.Trim(), input.Age!.Value, input.Email!.Trim());
    store.Users[user.Id] = user;
    return Results.Created($"/users/{user.Id}", user);
});
app.MapPut("/users/{id:int}", (int id, UserInput input, UserStore store) =>
{
    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    var updated = new User(id, input.Name!.Trim(), input.Age!.Value, input.Email!.Trim());
    for (var retries = 0; retries < 10; retries++)
    {
        if (!store.Users.TryGetValue(id, out var current)) return Results.NotFound();
        if (store.Users.TryUpdate(id, updated, current)) return Results.Ok(updated);
    }
    return Results.StatusCode(StatusCodes.Status409Conflict);
});
app.MapDelete("/users/{id:int}", (int id, UserStore store) =>
    store.Users.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());
app.Run();

static Dictionary<string, string[]> Validate(UserInput input)
{
    var errors = new Dictionary<string, string[]>();
    var name = input.Name?.Trim();
    if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        errors["name"] = ["Name is required and must contain at most 100 characters."];
    if (input.Age is null || input.Age < 0 || input.Age > 120)
        errors["age"] = ["Age must be between 0 and 120."];
    if (string.IsNullOrWhiteSpace(input.Email) || input.Email.Length > 254 || !new EmailAddressAttribute().IsValid(input.Email))
        errors["email"] = ["A valid email address is required."];
    return errors;
}
record User(int Id, string Name, int Age, string Email);
record UserInput(string? Name, int? Age, string? Email);
class UserStore
{
    private int _id;
    public ConcurrentDictionary<int, User> Users { get; } = new();
    public int NextId() => Interlocked.Increment(ref _id);
}
