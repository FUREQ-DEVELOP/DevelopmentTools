using FUREQ.Workspace.Application;

namespace FUREQ.Workspace.App.Presentation;

public sealed class WindowsActivityNotifier : IWorkspaceActivityNotifier
{
    private System.Windows.Forms.NotifyIcon? _icon;

    public void Show(string title, string message)
    {
        _icon ??= new System.Windows.Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Information,
            Text = "FUREQ Workspace",
            Visible = true
        };
        _icon.ShowBalloonTip(5000, Limit(title, 63), Limit(message, 255), System.Windows.Forms.ToolTipIcon.Info);
    }

    public void Dispose() => _icon?.Dispose();

    private static string Limit(string value, int length) => value.Length <= length ? value : value[..(length - 1)] + "…";
}
