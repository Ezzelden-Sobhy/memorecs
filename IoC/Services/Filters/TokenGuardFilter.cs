
using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace IoC.Services.Filters;

public sealed class TokenGuardFilter : IAsyncActionFilter
{
    private readonly IRecordService _recordService;
    private readonly IProductSettingService _productSettingService;

    public TokenGuardFilter(IRecordService validator, IProductSettingService productSettingService)
    {
        _recordService = validator;
        _productSettingService = productSettingService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Try to get "token" from action parameters first
        string? token =
            context.ActionArguments.TryGetValue("token", out var fromArgs) ? fromArgs as string :
                context.HttpContext.Request.Query["token"].FirstOrDefault();

        // (Optional) also support header if you want:
        token ??= context.HttpContext.Request.Headers["X-Token"].FirstOrDefault();

        if (token == null)
        {
            context.Result = new RedirectToActionResult("Index","Home", null);
            return; 
        }
        var record = await _recordService.GetRecordByTokenAsync(Extantion.Decode(token));
        var currentAction = context.RouteData.Values["action"]?.ToString().ToLower();

        if (record == null && currentAction != "index")
        {
            // redirect to Index of the *current* controller
            var currentController = context.RouteData.Values["controller"]?.ToString();
            context.Result = new RedirectToActionResult("Index", currentController, null);
            return; // short-circuit: action won't execute
        }
        if (record != null && record.RecordSetting != null)
        {

            var productSettings = await _productSettingService.GetProductSettingAsync(record.RecordSetting.ProductId, true);
            var valid = false;
            if (productSettings is { RecordTypes: not null } && productSettings.RecordTypes.Any())
            {
                valid = currentAction switch
                {
                    "voice" => productSettings.RecordTypes.Any(rt => rt == RecordType.Voice),
                    "resetvoice" => productSettings.RecordTypes.Any(rt => rt == RecordType.Voice),
                    
                    "video" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "addvideo" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "deletevideo" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "updatevideoorder" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "getvideos" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "publishvideo" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),
                    "resetvideos" => productSettings.RecordTypes.Any(rt => rt == RecordType.Video),

                    "link" => productSettings.RecordTypes.Any(rt => rt == RecordType.URL),
                    "resetlink" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),

                    "images" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "addimage" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "deleteimage" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "updateimageorder" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "getimages" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "publishimage" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    "resetimages" => productSettings.RecordTypes.Any(rt => rt == RecordType.Image),
                    
                    "note" => productSettings.RecordTypes.Any(rt => rt == RecordType.Note),
                    "index" =>true,
                    "lock" =>true,
                    _ => valid
                };

                if (!valid)
                {
                    // redirect to Index of the *current* controller
                    var currentController = context.RouteData.Values["controller"]?.ToString();
                    context.Result = new RedirectToActionResult("Index", currentController, null);
                    return; // short-circuit: action won't execute
                }
            }
        }
        await next(); // continue to the action
    }
}