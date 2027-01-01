using Xunit;

namespace Greeter.Tests;

public class GreetingTests
{
    [Theory]
    [InlineData("Ada", """{"message":"Hello, Ada"}""")]
    [InlineData(" Ada ", """{"message":"Hello, Ada"}""")]
    [InlineData("", """{"message":"Hello, world"}""")]
    [InlineData(null, """{"message":"Hello, world"}""")]
    public void Greets_by_name_or_the_world(string? name, string expected) =>
        Assert.Equal(expected, Greeting.For(name));
}
