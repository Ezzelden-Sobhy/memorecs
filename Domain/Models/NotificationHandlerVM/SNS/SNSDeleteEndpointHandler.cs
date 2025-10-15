using MediatR;

namespace Domain.Models.NotificationHandlerVM.SNS;

public class SNSDeleteEndpointHendler : INotification
{
    public ApplicationUser User { get; set; }
}
