namespace P8_IT330.Models;

public class UserModel
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ProfileImage { get; set; } = string.Empty;
    public DateTime? LastLogin { get; set; }
    public DateTime AccountCreated { get; set; } = DateTime.UtcNow;
}
