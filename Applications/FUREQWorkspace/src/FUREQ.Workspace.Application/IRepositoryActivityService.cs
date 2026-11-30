using FUREQ.Workspace.Domain;

namespace FUREQ.Workspace.Application;

public interface IRepositoryActivityService
{
    Task<RepositoryActivity> GetActivityAsync(string repositoryFullName, CancellationToken cancellationToken = default);
}

public interface IWorkspaceActivityNotifier : IDisposable
{
    void Show(string title, string message);
}
