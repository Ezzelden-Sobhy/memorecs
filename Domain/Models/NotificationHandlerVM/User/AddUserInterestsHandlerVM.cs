using MediatR;

namespace Domain.Models.NotificationHandlerVM.User;

public class AddUserInterestsHandlerVM : INotification
{
    public string UserId { get; set; }
}
