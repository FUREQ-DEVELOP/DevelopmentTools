namespace FUREQ.Workspace.Domain;

public sealed record WorkspaceUpdateRelease(
    string TagName,
    string Name,
    Version Version,
    string HtmlUrl,
    string AssetName,
    long AssetSize,
    string AssetUrl,
    string Sha256);
