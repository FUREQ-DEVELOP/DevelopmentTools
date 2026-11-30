using System.Net;
using System.Text;
using FUREQ.Workspace.Infrastructure;
using Xunit;

namespace FUREQ.Workspace.Tests;

public sealed class GitHubRepositoryActivityServiceTests
{
    [Fact]
    public async Task Loads_public_actions_artifacts_and_releases_without_authentication()
    {
        var handler = new ActivityHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubRepositoryActivityService(client);

        var activity = await service.GetActivityAsync("FUREQ-DEVELOP/DevelopmentTools", TestContext.Current.CancellationToken);

        Assert.Single(activity.Workflows);
        Assert.Equal("CI", activity.Workflows[0].Name);
        Assert.Single(activity.Runs);
        Assert.Equal("success", activity.Runs[0].Conclusion);
        Assert.Single(activity.Artifacts);
        Assert.Equal(4096, activity.Artifacts[0].SizeInBytes);
        Assert.Single(activity.Releases);
        Assert.Equal("v1.0.0", activity.Releases[0].TagName);
        Assert.Equal(4, handler.Requests.Count);
        Assert.All(handler.Requests, request =>
        {
            Assert.Null(request.Authorization);
            Assert.Contains("repos/FUREQ-DEVELOP/DevelopmentTools/", request.Path);
        });
    }

    [Theory]
    [InlineData("OTHER/Repository")]
    [InlineData("FUREQ-DEVELOP/../private")]
    [InlineData("FUREQ-DEVELOP/name/extra")]
    [InlineData("FUREQ-DEVELOP/name\n")]
    public async Task Rejects_repository_outside_allowed_name_before_network_call(string repository)
    {
        var handler = new ActivityHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubRepositoryActivityService(client);

        await Assert.ThrowsAsync<ArgumentException>(() => service.GetActivityAsync(repository, TestContext.Current.CancellationToken));

        Assert.Empty(handler.Requests);
    }

    private sealed class ActivityHandler : HttpMessageHandler
    {
        public List<(string Path, string? Authorization)> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.PathAndQuery;
            Requests.Add((path, request.Headers.Authorization?.ToString()));
            var body = path.Contains("/actions/workflows?", StringComparison.Ordinal)
                ? """{"workflows":[{"id":10,"name":"CI","path":".github/workflows/ci.yml","state":"active"}]}"""
                : path.Contains("/actions/runs?", StringComparison.Ordinal)
                    ? """{"workflow_runs":[{"id":20,"name":"CI","event":"push","head_branch":"main","status":"completed","conclusion":"success","created_at":"2026-11-27T00:00:00Z","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/actions/runs/20"}]}"""
                    : path.Contains("/actions/artifacts?", StringComparison.Ordinal)
                        ? """{"artifacts":[{"id":30,"name":"build.zip","size_in_bytes":4096,"expired":false,"expires_at":"2026-12-01T00:00:00Z","archive_download_url":"https://api.github.com/repos/FUREQ-DEVELOP/DevelopmentTools/actions/artifacts/30/zip"}]}"""
                        : """[{"id":40,"tag_name":"v1.0.0","name":"Release 1","published_at":"2026-11-26T00:00:00Z","prerelease":false,"html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/v1.0.0","assets":[{"name":"app.zip","size":1024,"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/v1.0.0/app.zip","digest":"sha256:abc"}]}]""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
        }
    }
}
