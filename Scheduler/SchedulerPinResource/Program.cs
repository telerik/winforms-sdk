using Telerik.WinControls;
using Telerik.WinControls.Themes;

namespace Telerik.TestingCS;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        _ = new FluentTheme();
        ThemeResolutionService.ApplicationThemeName = "Fluent";

        Application.Run(new Form1());
    }
}