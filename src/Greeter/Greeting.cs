using Newtonsoft.Json;

namespace Greeter;

public static class Greeting
{
    public static string For(string? name) =>
        JsonConvert.SerializeObject(new { message = $"Hello, {(string.IsNullOrWhiteSpace(name) ? "world" : name.Trim())}" });
}
