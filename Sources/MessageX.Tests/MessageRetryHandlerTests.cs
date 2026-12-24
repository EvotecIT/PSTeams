using System.Net;
using System.Net.Http.Headers;

namespace MessageX.Tests;

public sealed class MessageRetryHandlerTests {
    [Fact]
    public async Task RateLimitedMessageIsSentAgainWithTheSameContent() {
        var server = new ScriptedHandler(Limited(TimeSpan.Zero), new HttpResponseMessage(HttpStatusCode.OK));

        using var response = await SendAsync(server, new StringContent("hello"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { "hello", "hello" }, server.Bodies);
    }

    [Fact]
    public async Task ServerErrorsAreNotRepeatedBecauseTheMessageMayHaveArrived() {
        var server = new ScriptedHandler(new HttpResponseMessage(HttpStatusCode.BadGateway));

        using var response = await SendAsync(server, new StringContent("hello"));

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Single(server.Bodies);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(60)]
    public async Task MissingOrTooLongDelayReturnsTheRateLimitAtOnce(int? seconds) {
        var server = new ScriptedHandler(Limited(seconds is { } value ? TimeSpan.FromSeconds(value) : null));

        using var response = await SendAsync(server, new StringContent("hello"));

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Single(server.Bodies);
    }

    [Fact]
    public async Task RetriesStopAtTheLimit() {
        var server = new ScriptedHandler(Limited(TimeSpan.Zero), Limited(TimeSpan.Zero), Limited(TimeSpan.Zero));

        using var response = await SendAsync(server, new StringContent("hello"));

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal(3, server.Bodies.Count);
    }

    [Fact]
    public async Task StreamsAreNotRepeatedBecauseTheyMayBeConsumed() {
        var server = new ScriptedHandler(Limited(TimeSpan.Zero));

        using var response = await SendAsync(server, new StreamContent(new MemoryStream(new byte[] { 65 })));

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpMessageHandler server, HttpContent content) {
        using var client = new HttpClient(new MessageRetryHandler(server, 2, TimeSpan.FromSeconds(30)));
        return await client.PostAsync("https://example.test", content, TestContext.Current.CancellationToken);
    }

    private static HttpResponseMessage Limited(TimeSpan? delay) {
        var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter = delay is { } value ? new RetryConditionHeaderValue(value) : null;
        return response;
    }

    private sealed class ScriptedHandler : HttpMessageHandler {
        private readonly Queue<HttpResponseMessage> _responses;

        public ScriptedHandler(params HttpResponseMessage[] responses) => _responses = new(responses);

        public List<string> Bodies { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            Bodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
            return _responses.Dequeue();
        }
    }
}
