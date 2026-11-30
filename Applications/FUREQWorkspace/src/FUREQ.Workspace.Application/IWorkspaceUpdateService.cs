using FUREQ.Workspace.Domain;

namespace FUREQ.Workspace.Application;

public interface IWorkspaceUpdateService
{
    Task<WorkspaceUpdateRelease?> GetLatestAsync(CancellationToken cancellationToken = default);
    Task<string> DownloadVerifiedAsync(WorkspaceUpdateRelease release, string destinationPath, CancellationToken cancellationToken = default);
}
