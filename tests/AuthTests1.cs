using Xunit;

public class AuthTests1
{
    [Fact]
    public async Task Endpoint_1_Returns_Ok()
    {
        var client = TestServer.CreateClient();
        var response = await client.GetAsync("/health/1");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}
