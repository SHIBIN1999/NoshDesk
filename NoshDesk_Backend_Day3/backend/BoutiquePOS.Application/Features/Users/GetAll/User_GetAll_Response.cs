namespace BoutiquePOS.Application.Features.Users.GetAll;

public class User_GetAll_Response
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public Guid? PrimaryTerminalId { get; set; }
    public string? PrimaryTerminalName { get; set; }
    public bool HasPin { get; set; }
    public DateTime CreatedAt { get; set; }
}
