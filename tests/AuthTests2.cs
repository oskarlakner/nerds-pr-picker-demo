using Xunit;

public class AuthTests2
{
    [Fact]
    public async Task Endpoint_2_Returns_Ok()
    {
        var client = TestServer.CreateClient();
        var response = await client.GetAsync("/health/2");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}
