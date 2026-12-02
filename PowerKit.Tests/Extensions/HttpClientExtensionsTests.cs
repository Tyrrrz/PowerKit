using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class HttpClientExtensionsTests
{
    [Test]
    public async Task DownloadAsync_Test()
    {
        // Arrange
        using var http = new HttpClient();
        using var tempFile = TempFile.Create(false);

        // Act
        await http.DownloadAsync("https://example.com", tempFile.Path);

        // Assert
        new FileInfo(tempFile.Path).Length.Should().BeGreaterThan(0);
    }

    [Test]
    public async Task HeadAsync_Test()
    {
        // Arrange
        using var http = new HttpClient();

        // Act
        using var response = await http.HeadAsync("https://example.com");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
