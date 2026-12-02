using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class TextReaderExtensionsTests
{
    [Test]
    public async Task ReadLinesAsync_Test()
    {
        // Arrange
        using var reader = new StringReader("line1\nline2\nline3");

        // Act
        var result = await reader.ReadLinesAsync().ToListAsync();

        // Assert
        result.Should().Equal("line1", "line2", "line3");
    }

    [Test]
    public async Task ReadLinesAsync_Empty_Test()
    {
        // Arrange
        using var reader = new StringReader("");

        // Act
        var result = await reader.ReadLinesAsync().ToListAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public async Task ReadLinesAsync_SingleLine_Test()
    {
        // Arrange
        using var reader = new StringReader("hello");

        // Act
        var result = await reader.ReadLinesAsync().ToListAsync();

        // Assert
        result.Should().Equal("hello");
    }
}
