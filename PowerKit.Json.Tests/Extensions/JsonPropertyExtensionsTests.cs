using System.Linq;
using System.Text.Json;
using AwesomeAssertions;
using PowerKit.Json.Extensions;

namespace PowerKit.Json.Tests.Extensions;

public class JsonPropertyExtensionsTests
{
    [Test]
    public void Deconstruct_Test()
    {
        // Arrange
        var jsonProperty = JsonElement
            .Parse(
                """
                {
                  "name": "value"
                }
                """
            )
            .EnumerateObject()
            .First();

        // Act
        var (name, value) = jsonProperty;

        // Assert
        name.Should().Be("name");
        value.GetString().Should().Be("value");
    }
}
