using System.Windows.Input;
using WebServiceExample.Models;
using WebServiceExample.Services;

namespace WebServiceExample.ViewModels;

public class PostPageViewModel : BaseViewModel
{
    private Service _service;
    private string _postId = string.Empty;
    public string PostId
    {
        get => _postId;
        set
        {
            if (_postId == value) return;
            _postId = value;
            OnPropertyChanged(nameof(PostId));
        }
    }

    private Post _currentPost;
    public Post CurrentPost
    {
        get => _currentPost;
        set
        {
            if (_currentPost == value) return;
            _currentPost = value;
            OnPropertyChanged(nameof(CurrentPost));
        }
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage == value) return;
            _errorMessage = value;
            OnPropertyChanged(nameof(ErrorMessage));
            OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    private bool _hasResult;
    public bool HasResult
    {
        get => _hasResult;
        set
        {
            if (_hasResult == value) return;
            _hasResult = value;
            OnPropertyChanged(nameof(HasResult));
        }
    }

    public ICommand GetPostCommand { get; }

    public PostPageViewModel(Service service)
    {
        _service = service;
        GetPostCommand = new Command(async () => await LoadPostAsync());
    }

    private async Task LoadPostAsync()
    {
        ErrorMessage = string.Empty;
        HasResult = false;
        CurrentPost = null;

        if (!int.TryParse(PostId, out int id) || id <= 0)
        {
            ErrorMessage = $"קלט לא תקין. הערך הוא: '{PostId}'";
            return;
        }

        ErrorMessage = $"שולף פוסט מספר {id}...";
        ServiceResponse<Post> response = await _service.GetPostsByIdAsync(id);

        if (response.IsSuccess && response.Data != null)
        {
            ErrorMessage = string.Empty;
            CurrentPost = response.Data;
            HasResult = true;
        }
        else
        {
            ErrorMessage = string.IsNullOrWhiteSpace(response.ErrorMessage)
                ? "לא נמצאה רשומה עם המזהה שהוזן."
                : $"שגיאה בשליפת הנתונים: {response.ErrorMessage}";
        }
    }
}
