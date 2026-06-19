// Services/UserSessionService.cs
namespace EventEase.Services;

public class UserSessionService
{
    public event Action? OnUserChanged;

    private User? _currentUser;
    public User? CurrentUser
    {
        get => _currentUser;
        set
        {
            _currentUser = value;
            OnUserChanged?.Invoke();
        }
    }

    public bool IsLoggedIn => CurrentUser != null;

    public void Login(string username, string email)
    {
        CurrentUser = new User 
        { 
            Username = username, 
            Email = email, 
            LoginTime = DateTime.Now 
        };
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime LoginTime { get; set; }
    }
}