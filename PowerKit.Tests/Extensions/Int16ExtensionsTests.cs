using System.Globalization;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class Int16ExtensionsTests
{
    [Test]
    public void ParseOrNull_Test()
    {
        // Act & assert
        short.ParseOrNull("42", CultureInfo.InvariantCulture).Should().Be(42);
        short.ParseOrNull("-7", CultureInfo.InvariantCulture).Should().Be(-7);
        short.ParseOrNull("abc").Should().BeNull();
        short.ParseOrNull(null).Should().BeNull();
    }

    [Test]
    public void ParseOrDefault_Test()
    {
        // Act & assert
        short.ParseOrDefault("42", CultureInfo.InvariantCulture).Should().Be(42);
        short.ParseOrDefault("-7", CultureInfo.InvariantCulture).Should().Be(-7);
        short.ParseOrDefault("abc").Should().Be(0);
        short.ParseOrDefault("abc", -1).Should().Be(-1);
        short.ParseOrDefault(null).Should().Be(0);
    }
}
