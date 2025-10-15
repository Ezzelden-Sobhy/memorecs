using System.ComponentModel;
using MediatR;

namespace Domain.Models.NotificationHandlerVM.User;

public class UpdateUserHandlerVM : INotification
{
    public ApplicationUser User { get; set; }

    [DefaultValue(false)]
    public bool AddRole { get; set; }
}
