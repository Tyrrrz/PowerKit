using System;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class VersionExtensionsTests
{
    [Test]
    public void ToSemanticString_Test()
    {
        new Version(1, 2).ToSemanticString().Should().Be("1.2.0");
        new Version(1, 2, 3).ToSemanticString().Should().Be("1.2.3");
        new Version(1, 2, 3, 4).ToSemanticString().Should().Be("1.2.3.4");
        new Version(1, 2, 3, 0).ToSemanticString().Should().Be("1.2.3");
    }
}
