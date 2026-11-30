using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using FUREQ.Workspace.Application;
using FUREQ.Workspace.Domain;

namespace FUREQ.Workspace.Infrastructure;

public sealed class GitHubRepositoryActivityService(HttpClient httpClient) : IRepositoryActivityService
{
    private const string Organization = "FUREQ-DEVELOP";
    private static readonly Regex RepositoryNamePattern = new("\\A[A-Za-z0-9._-]{1,100}\\z", RegexOptions.Compiled);

    public async Task<RepositoryActivity> GetActivityAsync(string repositoryFullName, CancellationToken cancellationToken = default)
    {
        if (!repositoryFullName.StartsWith($"{Organization}/", StringComparison.Ordinal))
            throw new ArgumentException("FUREQ-DEVELOP内の公開リポジトリだけ取得できます。", nameof(repositoryFullName));

        var name = repositoryFullName[(Organization.Length + 1)..];
        if (!RepositoryNamePattern.IsMatch(name) || name is "." or "..")
            throw new ArgumentException("リポジトリ名が正しくありません。", nameof(repositoryFullName));

        var prefix = $"repos/{Organization}/{Uri.EscapeDataString(name)}";
        var workflows = await GetAsync<WorkflowList>($"{prefix}/actions/workflows?per_page=100", cancellationToken);
        var runs = await GetAsync<RunList>($"{prefix}/actions/runs?per_page=20", cancellationToken);
        var artifacts = await GetAsync<ArtifactList>($"{prefix}/actions/artifacts?per_page=20", cancellationToken);
        var releases = await GetAsync<ReleaseDto[]>($"{prefix}/releases?per_page=10", cancellationToken);

        return new RepositoryActivity(
            workflows.Workflows.Select(item => new GitHubWorkflow(item.Id, item.Name, item.Path, item.State)).ToArray(),
            runs.WorkflowRuns.Select(item => new GitHubWorkflowRun(item.Id, item.Name, item.Event, item.HeadBranch,
                item.Status, item.Conclusion, item.CreatedAt, item.HtmlUrl)).ToArray(),
            artifacts.Artifacts.Select(item => new GitHubArtifact(item.Id, item.Name, item.SizeInBytes,
                item.Expired, item.ExpiresAt, item.ArchiveDownloadUrl)).ToArray(),
            releases.Select(item => new GitHubRelease(item.Id, item.TagName, item.Name ?? item.TagName,
                item.PublishedAt, item.PreRelease, item.HtmlUrl,
                item.Assets.Select(asset => new GitHubReleaseAsset(asset.Name, asset.SizeInBytes,
                    asset.BrowserDownloadUrl, asset.Digest)).ToArray())).ToArray());
    }

    private async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.Add("X-GitHub-Api-Version", "2026-03-10");
        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("GitHub returned an invalid activity response.");
    }

    private sealed record WorkflowList([property: JsonPropertyName("workflows")] WorkflowDto[] Workflows);
    private sealed record WorkflowDto(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("path")] string Path,
        [property: JsonPropertyName("state")] string State);
    private sealed record RunList([property: JsonPropertyName("workflow_runs")] RunDto[] WorkflowRuns);
    private sealed record RunDto(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("event")] string Event,
        [property: JsonPropertyName("head_branch")] string HeadBranch,
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("conclusion")] string? Conclusion,
        [property: JsonPropertyName("created_at")] DateTimeOffset CreatedAt,
        [property: JsonPropertyName("html_url")] string HtmlUrl);
    private sealed record ArtifactList([property: JsonPropertyName("artifacts")] ArtifactDto[] Artifacts);
    private sealed record ArtifactDto(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("size_in_bytes")] long SizeInBytes,
        [property: JsonPropertyName("expired")] bool Expired,
        [property: JsonPropertyName("expires_at")] DateTimeOffset? ExpiresAt,
        [property: JsonPropertyName("archive_download_url")] string ArchiveDownloadUrl);
    private sealed record ReleaseDto(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("tag_name")] string TagName,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("published_at")] DateTimeOffset? PublishedAt,
        [property: JsonPropertyName("prerelease")] bool PreRelease,
        [property: JsonPropertyName("html_url")] string HtmlUrl,
        [property: JsonPropertyName("assets")] ReleaseAssetDto[] Assets);
    private sealed record ReleaseAssetDto(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("size")] long SizeInBytes,
        [property: JsonPropertyName("browser_download_url")] string BrowserDownloadUrl,
        [property: JsonPropertyName("digest")] string? Digest);
}
