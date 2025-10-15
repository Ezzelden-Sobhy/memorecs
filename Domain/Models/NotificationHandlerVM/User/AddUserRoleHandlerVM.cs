using MediatR;

namespace Domain.Models.NotificationHandlerVM.User;

public class AddUserRoleHandlerVM : INotification
{
    public string UserId { get; set; }
}
