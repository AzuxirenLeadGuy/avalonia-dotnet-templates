using Avalonia.Controls;
#if (CsMarkupOnly)
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.IO;
using System.Reflection;
#endif

namespace AvaloniaTest.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
#if (CsMarkupOnly)
        string assembly = Assembly.GetExecutingAssembly().GetName().Name ?? "";
        Title = assembly;
        Content = new MainView();
        Stream stream = AssetLoader.Open(new($"avares://{assembly}/Assets/avalonia-logo.ico"));
        var bitmap = new Bitmap(stream);
        Icon = new(bitmap);
#else
        InitializeComponent();
#endif
    }
}
