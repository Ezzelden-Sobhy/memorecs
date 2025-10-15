using Application.Service.Interface;
using Application.ViewModels.Logins;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Logins;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class LoginTrackService : ILoginTrackService
{
    private readonly UnitOfWork _UoW;

    public LoginTrackService(UnitOfWork uoW)
    {
        _UoW = uoW;
    }

    public async ValueTask AddAsync(LoginTrackVM loginTrackVM)
    {
        try
        {
            var loginTracks = _UoW.LoginTracks.GetQuery(true);
            var loginUserList = await loginTracks.Where(e => e.UserId == loginTrackVM.UserId && e.SessionId != loginTrackVM.SessionId).ToListAsync();

            foreach (var item in loginUserList)
            {
                item.IsLogged = false;
                item.UpdatedOnUtc = Extantion.AddUtcTime();
            }
            await _UoW.SaveChangesAsync(false);

            var lastLoginTrack = await loginTracks.Where(e => e.UserId == loginTrackVM.UserId && e.SessionId == loginTrackVM.SessionId).OrderByDescending(e => e.Id).FirstOrDefaultAsync();
            if (lastLoginTrack == null)
            {
                lastLoginTrack = new LoginTrack
                {
                    IsLogged = true,
                    SessionId = loginTrackVM.SessionId,
                    UserId = loginTrackVM.UserId,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                };
                await _UoW.LoginTracks.AddAsync(lastLoginTrack);
                await _UoW.SaveChangesAsync(false);
            }
            else
            {
                lastLoginTrack.IsLogged = true;
                lastLoginTrack.UpdatedOnUtc = Extantion.AddUtcTime();
                await _UoW.SaveChangesAsync(false);
            }
        }
        catch (Exception ex)
        {

        }
    }
}
