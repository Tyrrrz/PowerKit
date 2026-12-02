using System;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class AggregateExceptionExtensionsTests
{
    [Test]
    public void TryGetSingle_Test()
    {
        // Arrange
        var inner = new Exception("only");

        // Act & assert
        new AggregateException(inner).TryGetSingle().Should().BeSameAs(inner);
    }

    [Test]
    public void TryGetSingle_Multiple_Test()
    {
        // Act & assert
        new AggregateException(new Exception("a"), new Exception("b"))
            .TryGetSingle()
            .Should()
            .BeNull();
    }

    [Test]
    public void TryGetSingle_Nested_Test()
    {
        // Arrange
        var leaf = new Exception("leaf");

        // Act & assert
        new AggregateException(new AggregateException(leaf))
            .TryGetSingle()
            .Should()
            .BeSameAs(leaf);
    }

    [Test]
    public void TryGetSingle_NestedMultiple_Test()
    {
        // Act & assert
        new AggregateException(new AggregateException(new Exception("a"), new Exception("b")))
            .TryGetSingle()
            .Should()
            .BeNull();
    }
}
