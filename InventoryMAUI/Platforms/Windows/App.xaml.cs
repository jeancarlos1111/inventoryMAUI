using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InventoryMAUI.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.UnhandledException += (sender, e) =>
            {
                try
                {
                    var logPath = System.IO.Path.Combine(AppContext.BaseDirectory, "startup_crash.log");
                    System.IO.File.WriteAllText(logPath, $"[{DateTime.Now:O}] WinUI UnhandledException: {e.Message}\n{e.Exception}\n");
                }
                catch { }
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                try
                {
                    var logPath = System.IO.Path.Combine(AppContext.BaseDirectory, "startup_crash.log");
                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:O}] AppDomain UnhandledException:\n{e.ExceptionObject}\n");
                }
                catch { }
            };

            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
