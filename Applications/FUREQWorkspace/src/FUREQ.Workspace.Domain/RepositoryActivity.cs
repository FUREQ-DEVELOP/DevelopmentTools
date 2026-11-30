namespace FUREQ.Workspace.Domain;

public sealed record GitHubWorkflow(long Id, string Name, string Path, string State);

public sealed record GitHubWorkflowRun(
    long Id, string Name, string Event, string Branch, string Status, string? Conclusion,
    DateTimeOffset CreatedAt, string HtmlUrl);

public sealed record GitHubArtifact(
    long Id, string Name, long SizeInBytes, bool Expired, DateTimeOffset? ExpiresAt, string DownloadUrl);

public sealed record GitHubRelease(
    long Id, string TagName, string Name, DateTimeOffset? PublishedAt, bool PreRelease,
    string HtmlUrl, IReadOnlyList<GitHubReleaseAsset> Assets);

public sealed record GitHubReleaseAsset(string Name, long SizeInBytes, string DownloadUrl, string? Digest);

public sealed record RepositoryActivity(
    IReadOnlyList<GitHubWorkflow> Workflows,
    IReadOnlyList<GitHubWorkflowRun> Runs,
    IReadOnlyList<GitHubArtifact> Artifacts,
    IReadOnlyList<GitHubRelease> Releases);

public sealed record WorkspaceNotification(
    string Id, string Repository, string Category, string Title, string Summary,
    DateTimeOffset CreatedAt, string Url);
