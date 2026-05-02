using Backend.Services.Geet;

namespace Backend.Services.Greet;

public class GreetingService : IGreetingService
{
    public string GetGreeting(string name) => $"Hello, {name}";
}

