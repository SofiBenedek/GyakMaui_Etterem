using GyakMaui.ViewModel;

namespace GyakMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainWindowViewModel();
    }
}
