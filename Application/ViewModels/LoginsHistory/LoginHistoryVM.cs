using Domain.Models.LoginsHistory;

namespace Application.ViewModels.LoginsHistory;

public class LoginHistoryVM
{
    public string UserId { get; set; }
    public LoginStatus Status { get; set; }
    public string Message { get; set; }
    public string? IpAddress { get; set; }


}
