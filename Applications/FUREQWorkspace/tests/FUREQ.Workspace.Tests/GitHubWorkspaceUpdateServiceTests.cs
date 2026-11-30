using System.Net;
using System.Security.Cryptography;
using System.Text;
using FUREQ.Workspace.Domain;
using FUREQ.Workspace.Infrastructure;
using Xunit;

namespace FUREQ.Workspace.Tests;

public sealed class GitHubWorkspaceUpdateServiceTests
{
    [Fact]
    public async Task Finds_highest_product_release_with_exact_asset_and_digest()
    {
        var zip = Encoding.UTF8.GetBytes("trial zip payload");
        var digest = Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant();
        using var client = new HttpClient(new UpdateHandler(zip, digest)) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubWorkspaceUpdateService(client);

        var release = await service.GetLatestAsync(TestContext.Current.CancellationToken);

        Assert.NotNull(release);
        Assert.Equal(new Version(0, 2, 0), release.Version);
        Assert.Equal("FUREQWorkspace-win-x64.zip", release.AssetName);
        Assert.Equal(digest, release.Sha256);
    }

    [Fact]
    public async Task Downloads_only_after_size_and_sha256_verification()
    {
        var zip = Encoding.UTF8.GetBytes("verified zip");
        var digest = Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant();
        using var client = new HttpClient(new UpdateHandler(zip, digest)) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubWorkspaceUpdateService(client);
        var release = await service.GetLatestAsync(TestContext.Current.CancellationToken);
        Assert.NotNull(release);
        var destination = Path.Combine(Path.GetTempPath(), $"fureq-update-{Guid.NewGuid():N}.zip");
        try
        {
            var returnedDigest = await service.DownloadVerifiedAsync(release, destination, TestContext.Current.CancellationToken);
            Assert.Equal(digest, returnedDigest);
            Assert.Equal(zip, await File.ReadAllBytesAsync(destination, TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<IOException>(() => service.DownloadVerifiedAsync(release, destination, TestContext.Current.CancellationToken));
        }
        finally
        {
            if (File.Exists(destination)) File.Delete(destination);
        }
    }

    [Fact]
    public async Task Rejects_checksum_mismatch_without_leaving_partial_file()
    {
        var zip = Encoding.UTF8.GetBytes("bad payload");
        using var client = new HttpClient(new UpdateHandler(zip, new string('0', 64))) { BaseAddress = new Uri("https://api.github.com/") };
        var service = new GitHubWorkspaceUpdateService(client);
        var release = await service.GetLatestAsync(TestContext.Current.CancellationToken);
        Assert.NotNull(release);
        var destination = Path.Combine(Path.GetTempPath(), $"fureq-update-{Guid.NewGuid():N}.zip");
        try
        {
            await Assert.ThrowsAsync<InvalidDataException>(() => service.DownloadVerifiedAsync(release, destination, TestContext.Current.CancellationToken));
            Assert.False(File.Exists(destination));
        }
        finally
        {
            if (File.Exists(destination)) File.Delete(destination);
        }
    }

    private sealed class UpdateHandler(byte[] payload, string digest) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.Host == "api.github.com")
            {
                const string tag1 = "fureq-workspace-v0.1.0";
                const string tag2 = "fureq-workspace-v0.2.0";
                var json = $$"""
                [
                  {"tag_name":"{{tag1}}","name":"Trial","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/{{tag1}}","assets":[{"name":"FUREQWorkspace-win-x64.zip","size":{{payload.Length}},"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/{{tag1}}/FUREQWorkspace-win-x64.zip","digest":"sha256:{{digest}}"}]},
                  {"tag_name":"{{tag2}}","name":"Stable","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/{{tag2}}","assets":[{"name":"FUREQWorkspace-win-x64.zip","size":{{payload.Length}},"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/{{tag2}}/FUREQWorkspace-win-x64.zip","digest":"sha256:{{digest}}"}]},
                  {"tag_name":"fureq-workspace-v0.99.0.1","name":"Invalid version","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/fureq-workspace-v0.99.0.1","assets":[{"name":"FUREQWorkspace-win-x64.zip","size":{{payload.Length}},"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/fureq-workspace-v0.99.0.1/FUREQWorkspace-win-x64.zip","digest":"sha256:{{digest}}"}]},
                  {"tag_name":"fureq-workspace-v0.99.0","name":"Mismatched asset tag","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/fureq-workspace-v0.99.0","assets":[{"name":"FUREQWorkspace-win-x64.zip","size":{{payload.Length}},"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/v0.99.0/FUREQWorkspace-win-x64.zip","digest":"sha256:{{digest}}"}]},
                  {"tag_name":"v99.0.0","name":"Other product","html_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/tag/v99.0.0","assets":[{"name":"FUREQWorkspace-win-x64.zip","size":{{payload.Length}},"browser_download_url":"https://github.com/FUREQ-DEVELOP/DevelopmentTools/releases/download/v99.0.0/FUREQWorkspace-win-x64.zip","digest":"sha256:{{digest}}"}]}
                ]
                """;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(payload) });
        }
    }
}
