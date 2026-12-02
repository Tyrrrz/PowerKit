using System;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class FunctionalExtensionsTests
{
    [Test]
    public void Pipe_Test()
    {
        // Act & assert
        5.Pipe(x => x * 2).Should().Be(10);
        "hello".Pipe(s => s.ToUpper()).Pipe(s => s + "!").Should().Be("HELLO!");
    }

    [Test]
    public void NullIf_ReferenceType_Test()
    {
        // Act & assert
        "hello".NullIf(v => v == "hello").Should().BeNull();
        "world".NullIf(v => v == "hello").Should().Be("world");
    }

    [Test]
    public void NullIf_Test()
    {
        // Act & assert
        0.NullIf(v => v == 0).Should().BeNull();
        5.NullIf(v => v == 0).Should().Be(5);
    }

    [Test]
    public void NullIfDefault_Test()
    {
        // Act & assert
        0.NullIfDefault().Should().BeNull();
        42.NullIfDefault().Should().Be(42);
        Guid.Empty.NullIfDefault().Should().BeNull();
        Guid.NewGuid().NullIfDefault().Should().NotBeNull();
    }

    [Test]
    public void NullIfEmpty_Test()
    {
        // Act & assert
        "hello".NullIfEmpty().Should().Be("hello");
        "".NullIfEmpty().Should().BeNull();
        "   ".NullIfEmpty().Should().Be("   ");
    }

    [Test]
    public void NullIfWhiteSpace_Test()
    {
        // Act & assert
        "hello".NullIfWhiteSpace().Should().Be("hello");
        "   ".NullIfWhiteSpace().Should().BeNull();
        "".NullIfWhiteSpace().Should().BeNull();
    }
}
