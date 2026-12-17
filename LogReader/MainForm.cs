using Microsoft.AspNetCore.Components.WebView;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;

namespace LogReader;

public partial class MainForm : Form
{
    public MainForm(IServiceProvider provider)
    {
        InitializeComponent();

        _view.HostPage = "wwwroot\\index.html";
        _view.Services = provider;
        _view.RootComponents.Add<App>("#app");
        // Only allow navigation inside the app; the WebView picks OpenInWebView for the app's own origin (0.0.0.1 in the
        // .NET 11 package, 0.0.0.0 in the .NET 8 one), so the host must not be hardcoded here.
        _view.UrlLoading += (_, args) =>
        {
            if (args.UrlLoadingStrategy != UrlLoadingStrategy.OpenInWebView)
                args.UrlLoadingStrategy = UrlLoadingStrategy.CancelLoad;
        };
    }
}