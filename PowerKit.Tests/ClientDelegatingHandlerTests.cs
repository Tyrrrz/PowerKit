using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PowerKit.Tests;

public class ClientDelegatingHandlerTests
{
    [Test]
    public async Task SendAsync_Test()
    {
        // Arrange
        using var innerClient = new HttpClient();
        using var handler = new ClientDelegatingHandler(innerClient);
        using var http = new HttpClient(handler);

        // Act
        using var response = await http.GetAsync("https://example.com");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
