using Mobile.ViewModels;

namespace Mobile.Views;

public partial class MainPage : ContentPage
{
    // variables:
    
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
    
    // methods:

}