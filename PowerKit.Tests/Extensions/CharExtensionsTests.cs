using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class CharExtensionsTests
{
    [Test]
    public void Repeat_Test()
    {
        // Act & assert
        'a'.Repeat(3).Should().Be("aaa");
        'x'.Repeat(1).Should().Be("x");
        'z'.Repeat(0).Should().Be("");
    }
}
