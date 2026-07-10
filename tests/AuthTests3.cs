using Xunit;

public class AuthTests3
{
    [Fact]
    public async Task Endpoint_3_Returns_Ok()
    {
        var client = TestServer.CreateClient();
        var response = await client.GetAsync("/health/3");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }
}
