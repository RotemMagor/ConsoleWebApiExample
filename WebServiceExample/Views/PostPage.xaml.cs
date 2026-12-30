using WebServiceExample.ViewModels;

namespace WebServiceExample.Views;

public partial class PostPage : ContentPage
{
    public PostPage(PostPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}