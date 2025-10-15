using Domain.Models.Base;

namespace Domain.Models.LoginsHistory;

public class LoginHistory : EntityBase<int>
{
    public string UserId { get; set; }
    public LoginStatus Status { get; set; }
    public string Message { get; set; }
    public string? IpAddress { get; set; }
    public ApplicationUser? User { get; set; }
}

public enum LoginStatus
{
    Failed,
    Succeeded,
}
