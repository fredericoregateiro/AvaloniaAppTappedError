using Avalonia.Controls;

namespace AvaloniaAppTappedError.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
        }

        private void Border_Tapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            Log.Text = "Tapped event triggered on border";
        }

        private void Button_Tapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            Log.Text = "Tapped event triggered on button";
        }
    }
}