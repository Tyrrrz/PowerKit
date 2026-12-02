using System.IO;
using AwesomeAssertions;

namespace PowerKit.Tests;

public class TempFileTests
{
    [Test]
    public void GeneratePath_Test()
    {
        // Act
        var path = TempFile.GeneratePath();

        // Assert
        path.Should().NotBeNullOrEmpty();
        File.Exists(path).Should().BeFalse();
    }

    [Test]
    public void Create_Test()
    {
        // Act
        using var tempFile = TempFile.Create();

        // Assert
        File.Exists(tempFile.Path).Should().BeTrue();
    }

    [Test]
    public void Create_WithoutPreCreate_Test()
    {
        // Act
        using var tempFile = TempFile.Create(false);

        // Assert
        File.Exists(tempFile.Path).Should().BeFalse();
    }

    [Test]
    public void Dispose_Test()
    {
        // Arrange
        using var tempFile = TempFile.Create();

        // Act
        tempFile.Dispose();

        // Assert
        File.Exists(tempFile.Path).Should().BeFalse();
    }

    [Test]
    public void Dispose_AlreadyDeleted_Test()
    {
        // Arrange
        using var tempFile = TempFile.Create();
        File.Delete(tempFile.Path);

        // Act & assert
        var act = tempFile.Dispose;
        act.Should().NotThrow();
    }
}
