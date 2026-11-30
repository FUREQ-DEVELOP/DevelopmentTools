using FUREQ.Workspace.App.Presentation;
using System.Diagnostics;
using System.Windows.Navigation;
using MessageBox = System.Windows.MessageBox;

namespace FUREQ.Workspace.App;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void OpenGitHubLink(object sender, RequestNavigateEventArgs e)
    {
        if (e.Uri is { IsAbsoluteUri: true, Scheme: "https", Host: "github.com" } uri)
        {
            try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); }
            catch (Exception) { MessageBox.Show("GitHubページを開けませんでした。", "FUREQ Workspace", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information); }
        }
        e.Handled = true;
    }
}
