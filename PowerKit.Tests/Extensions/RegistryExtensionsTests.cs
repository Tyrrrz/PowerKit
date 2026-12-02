using System;
using System.Runtime.Versioning;
using AwesomeAssertions;
using Microsoft.Win32;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class RegistryExtensionsTests
{
    [Test]
    [SupportedOSPlatform("windows")]
    public void OpenKey_Test()
    {
        if (!(OperatingSystem.IsWindows()))
            Skip.Test("Not applicable in this environment.");

        // Act
        using var key = RegistryHive.CurrentUser.OpenKey(RegistryView.Default);

        // Assert
        key.Should().NotBeNull();
        key.Name.Should().Be(Registry.CurrentUser.Name);
    }

    [Test]
    [SupportedOSPlatform("windows")]
    public void ContainsSubKey_Exists_Test()
    {
        if (!(OperatingSystem.IsWindows()))
            Skip.Test("Not applicable in this environment.");

        // Arrange
        using var key = Registry.CurrentUser.OpenSubKey("Software", true)!;
        var subKeyName = $"PowerKit.Tests.{Guid.NewGuid():N}";

        try
        {
            using var subKey = key.CreateSubKey(subKeyName);

            // Act & assert
            key.ContainsSubKey(subKeyName).Should().BeTrue();
        }
        finally
        {
            key.DeleteSubKeyTree(subKeyName, false);
        }
    }

    [Test]
    [SupportedOSPlatform("windows")]
    public void ContainsSubKey_NotExists_Test()
    {
        if (!(OperatingSystem.IsWindows()))
            Skip.Test("Not applicable in this environment.");

        // Arrange
        using var key = Registry.CurrentUser.OpenSubKey("Software", false)!;

        // Act & assert
        key.ContainsSubKey("this-sub-key-definitely-does-not-exist").Should().BeFalse();
    }
}
