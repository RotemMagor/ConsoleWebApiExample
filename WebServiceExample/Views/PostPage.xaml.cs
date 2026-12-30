namespace WebServiceExample.Views;

public partial class PostPage : ContentPage
{
    public PostPage(ViewModels.PostPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}