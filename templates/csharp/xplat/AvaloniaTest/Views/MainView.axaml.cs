using Avalonia.Controls;

namespace AvaloniaTest.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
#if (CsMarkupOnly)
        Content = new StackPanel()
        {
            Children =
            {
                new TextBlock()
                {
                    Text = "Hello from NoXaml",
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
                    FontSize = 35,
                }
            }
        };
#else
        InitializeComponent();
#endif
    }
}
