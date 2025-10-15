using Application.Service.Interface.Base;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Service.Helpers
{
    public class ServiceLogger
    {
        public static void AttachServiceLogger(IService service, ILogger logger)
        {
            service.ServiceLogger += (s, PassedMessage) => logger.Log(LogLevel.Information, PassedMessage);
        }
        
        public static void AttachServiceLoggerByMediator(IService service, IMediator _mediator, IHttpContextAccessor _httpContext, UserManager<ApplicationUser> _userManager, string? controller = null, string? action =null)
        {
            service.ServiceLogger += (s, PassedMessage) =>
            {
              
                _mediator.Publish(new LogAddViewModel()
                {
                    ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                    IpAddress = Config.GetIpAddress(_httpContext),
                    Table = action,
                    Action = controller,
                    Details = PassedMessage,
                });
            };
        }

    }
}
