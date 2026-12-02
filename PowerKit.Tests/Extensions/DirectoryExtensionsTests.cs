using System;
using System.IO;
using System.Runtime.Versioning;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class DirectoryExtensionsTests
{
    [Test]
    public void CheckWriteAccess_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();

        // Act
        var result = Directory.CheckWriteAccess(tempDir.Path);

        // Assert
        result.Should().BeTrue();
    }

    [Test]
    public void CheckWriteAccess_ReadOnly_Test()
    {
        // FileAttributes.ReadOnly removes write bits on Unix but has no effect on directories on Windows
        if (OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess)
            Skip.Test("Not applicable in this environment.");

        // Arrange
        using var tempDir = TempDirectory.Create();
        var dirInfo = new DirectoryInfo(tempDir.Path);
        dirInfo.Attributes |= FileAttributes.ReadOnly;

        try
        {
            // Act
            var result = Directory.CheckWriteAccess(tempDir.Path);

            // Assert
            result.Should().BeFalse();
        }
        finally
        {
            dirInfo.Attributes &= ~FileAttributes.ReadOnly;
        }
    }

    [Test]
    public void Copy_Test()
    {
        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        File.WriteAllText(Path.Combine(sourceDirectory.Path, "file.txt"), "hello");

        // Act
        Directory.Copy(sourceDirectory.Path, destinationDirectory.Path);

        // Assert
        File.ReadAllText(Path.Combine(destinationDirectory.Path, "file.txt")).Should().Be("hello");
    }

    [Test]
    public void Copy_Nested_Test()
    {
        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        Directory.CreateDirectory(Path.Combine(sourceDirectory.Path, "sub"));
        File.WriteAllText(Path.Combine(sourceDirectory.Path, "sub", "file.txt"), "nested");

        // Act
        Directory.Copy(sourceDirectory.Path, destinationDirectory.Path);

        // Assert
        File.ReadAllText(Path.Combine(destinationDirectory.Path, "sub", "file.txt"))
            .Should()
            .Be("nested");
    }

    [Test]
    public void Copy_Overwrite_Test()
    {
        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        File.WriteAllText(Path.Combine(sourceDirectory.Path, "file.txt"), "new");
        File.WriteAllText(Path.Combine(destinationDirectory.Path, "file.txt"), "old");

        // Act
        Directory.Copy(sourceDirectory.Path, destinationDirectory.Path, true);

        // Assert
        File.ReadAllText(Path.Combine(destinationDirectory.Path, "file.txt")).Should().Be("new");
    }

    [Test]
    public void Copy_NoOverwrite_Test()
    {
        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        File.WriteAllText(Path.Combine(sourceDirectory.Path, "file.txt"), "source");
        File.WriteAllText(Path.Combine(destinationDirectory.Path, "file.txt"), "existing");

        // Act
        var act = () => Directory.Copy(sourceDirectory.Path, destinationDirectory.Path, false);

        // Assert
        act.Should().Throw<IOException>();
    }

    [Test]
    public void Copy_Truncates_Test()
    {
        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        File.WriteAllText(Path.Combine(sourceDirectory.Path, "file.txt"), "hi");
        File.WriteAllText(Path.Combine(destinationDirectory.Path, "file.txt"), "longer content");

        // Act
        Directory.Copy(sourceDirectory.Path, destinationDirectory.Path, true);

        // Assert
        File.ReadAllText(Path.Combine(destinationDirectory.Path, "file.txt")).Should().Be("hi");
    }

    [Test]
    [UnsupportedOSPlatform("windows")]
    public void Copy_UnixFileMode_Test()
    {
        if (OperatingSystem.IsWindows())
            Skip.Test("Not applicable in this environment.");

        // Arrange
        using var sourceDirectory = TempDirectory.Create();
        using var destinationDirectory = TempDirectory.Create();

        var sourceFilePath = Path.Combine(sourceDirectory.Path, "file.sh");
        File.WriteAllText(sourceFilePath, "#!/bin/sh");
        File.SetUnixFileMode(
            sourceFilePath,
            UnixFileMode.UserRead
                | UnixFileMode.UserWrite
                | UnixFileMode.UserExecute
                | UnixFileMode.GroupRead
                | UnixFileMode.GroupExecute
                | UnixFileMode.OtherRead
                | UnixFileMode.OtherExecute
        );

        // Act
        Directory.Copy(sourceDirectory.Path, destinationDirectory.Path);

        // Assert
        File.GetUnixFileMode(Path.Combine(destinationDirectory.Path, "file.sh"))
            .Should()
            .Be(File.GetUnixFileMode(sourceFilePath));
    }

    [Test]
    public void CreateForFile_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();
        var filePath = Path.Combine(tempDir.Path, "sub", "nested", "file.txt");

        // Act
        Directory.CreateForFile(filePath);

        // Assert
        Directory.Exists(Path.Combine(tempDir.Path, "sub", "nested")).Should().BeTrue();
        File.Exists(filePath).Should().BeFalse();
    }

    [Test]
    public void Reset_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();
        File.WriteAllText(Path.Combine(tempDir.Path, "test.txt"), "test");

        // Act
        Directory.Reset(tempDir.Path);

        // Assert
        Directory.Exists(tempDir.Path).Should().BeTrue();
        Directory.GetFileSystemEntries(tempDir.Path).Should().BeEmpty();
    }

    [Test]
    public void Reset_NonExistent_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();
        var dirPath = Path.Combine(tempDir.Path, "nonexistent");

        // Act
        Directory.Reset(dirPath);

        // Assert
        Directory.Exists(dirPath).Should().BeTrue();
        Directory.GetFileSystemEntries(dirPath).Should().BeEmpty();
    }

    [Test]
    public void TryDelete_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();

        // Act
        var result = Directory.TryDelete(tempDir.Path);

        // Assert
        result.Should().BeTrue();
        Directory.Exists(tempDir.Path).Should().BeFalse();
    }

    [Test]
    public void TryDelete_NonExisting_Test()
    {
        // Act
        var result = Directory.TryDelete(
            Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())
        );

        // Assert
        result.Should().BeFalse();
    }

    [Test]
    public void TryDelete_NonEmpty_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();
        File.WriteAllText(Path.Combine(tempDir.Path, "file.txt"), "hello");

        // Act
        var result = Directory.TryDelete(tempDir.Path, false);

        // Assert
        result.Should().BeFalse();
        Directory.Exists(tempDir.Path).Should().BeTrue();
    }

    [Test]
    public void TryDelete_NonEmpty_Recursive_Test()
    {
        // Arrange
        using var tempDir = TempDirectory.Create();
        File.WriteAllText(Path.Combine(tempDir.Path, "file.txt"), "hello");

        // Act
        var result = Directory.TryDelete(tempDir.Path, true);

        // Assert
        result.Should().BeTrue();
        Directory.Exists(tempDir.Path).Should().BeFalse();
    }
}
