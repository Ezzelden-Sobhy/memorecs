using Application.Service.Helpers;
using Application.Service.Interface;
using Application.Service.Interface.Base;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace Admin.Controllers.Base
{
    public abstract class LoggedControllerBase : Controller
    {
        protected LoggedControllerBase(IEnumerable<IService> services, ILogger logger) 
        {
            foreach (var serviceItem in services)
            {
                serviceItem.ServiceLogger += (s, PassedMessage) => logger.Log(LogLevel.Information, PassedMessage); //implementation for the service logger event available in the service base
            }
        }
       
        protected LoggedControllerBase(IService service, ILogger logger)
        {
            ServiceLogger.AttachServiceLogger(service, logger);
        }

        
        protected  LoggedControllerBase(IService service, IMediator _mediator, IHttpContextAccessor _httpContent, UserManager<ApplicationUser> _userManager)
        {
            ServiceLogger.AttachServiceLoggerByMediator(service, _mediator, _httpContent, _userManager, GetControllerName(_httpContent) , GetActionName(_httpContent));
        }

        protected LoggedControllerBase()
        {
            
        }

        public string? GetControllerName(IHttpContextAccessor? _httpContent)
        {
            if (_httpContent == null || _httpContent.HttpContext == null)
            {
                // HttpContext might not be available, depending on where and when you're trying to access it
                return null;
            }

            var routeData = _httpContent.HttpContext.GetRouteData();

            // The values for "controller" and "action" depend on the route template defined in your route setup
            return routeData.Values["controller"]?.ToString();

        }
        
        public string? GetActionName(IHttpContextAccessor? _httpContent)
        {
            if (_httpContent == null || _httpContent.HttpContext == null)
            {
                // HttpContext might not be available, depending on where and when you're trying to access it
                return null;
            }

            var routeData = _httpContent.HttpContext.GetRouteData();

            // The values for "controller" and "action" depend on the route template defined in your route setup
            return routeData.Values["action"]?.ToString();


        }
    }
}
