using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class ProcessExtensionsTests
{
    [Test]
    public async Task IsRunning_NotRunning_Test()
    {
        // Arrange
        using var process = Process.Start(
            new ProcessStartInfo("dotnet", "--version") { RedirectStandardOutput = true }
        )!;

        await process.WaitForExitAsync();
        var processId = process.Id;

        // Act & assert
        Process.IsRunning(processId).Should().BeFalse();
        Process.IsRunning(Environment.ProcessId).Should().BeTrue();
    }

    [Test]
    public async Task Start_Test()
    {
        // Act
        using var process = Process.Start("dotnet", ["--version"]);
        await process.WaitForExitAsync();

        // Assert
        process.ExitCode.Should().Be(0);
    }
}
