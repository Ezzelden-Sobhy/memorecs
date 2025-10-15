using Application.ViewModels.Logins;

namespace Application.Service.Interface;

public interface ILoginTrackService
{
    ValueTask AddAsync(LoginTrackVM loginTrackVM);
}
