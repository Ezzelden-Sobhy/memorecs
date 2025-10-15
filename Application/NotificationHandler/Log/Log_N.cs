using Application.Service.Interface;
using Domain.Models.NotificationHandlerVM;
using Hangfire;
using MediatR;

namespace Application.NotificationHandler;

public class Log_N : INotificationHandler<LogAddViewModel> {
    
    readonly ILogService _logRepository;
    
    public Log_N(ILogService logRepository)
    {
        _logRepository = logRepository;
    }
    
    public async Task Handle(LogAddViewModel notification, CancellationToken cancellationToken)
    {
        BackgroundJob.Enqueue(() => _logRepository.AddLogAsync(notification));
    }
}
