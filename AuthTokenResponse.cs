namespace RailwayErp.MvvmDemo.Models;

public class AuthTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string UserName { get; set; } = string.Empty;
}
