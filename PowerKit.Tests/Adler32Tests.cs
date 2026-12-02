using System;
using System.IO;
using AwesomeAssertions;

namespace PowerKit.Tests;

public class Adler32Tests
{
    [Test]
    public void Hash_Stream_Test()
    {
        // Arrange
        using var stream = new MemoryStream("Wikipedia"u8.ToArray());

        // Act
        var hash = Adler32.Hash(stream);

        // Assert
        hash.Should().Be(0x11E60398u);
    }

    [Test]
    public void Hash_ByteArray_Test()
    {
        // Arrange
        var data = "Wikipedia"u8.ToArray();

        // Act
        var hash = Adler32.Hash(data);

        // Assert
        hash.Should().Be(0x11E60398u);
    }

    [Test]
    public void Hash_Span_Test()
    {
        // Arrange
        var data = "Wikipedia"u8.ToArray();

        // Act
        var hash = Adler32.Hash((ReadOnlySpan<byte>)data);

        // Assert
        hash.Should().Be(0x11E60398u);
    }

    [Test]
    public void Hash_EmptyData_Test()
    {
        // Act
        var hash = Adler32.Hash([]);

        // Assert
        hash.Should().Be(1u);
    }
}
