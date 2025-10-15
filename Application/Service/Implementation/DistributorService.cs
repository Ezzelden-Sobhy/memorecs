using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Users;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Distributor;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class DistributorService : ServiceBase<Distributor>, IDistributorService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;
    private readonly UserManager<ApplicationUser> _userManager;

    public DistributorService(IMapper mapper, UnitOfWork uoW, UserManager<ApplicationUser> userManager)
    {
        _mapper = mapper;
        _UoW = uoW;
        _userManager = userManager;
    }

    public async Task<bool> AddAsync(Distributor distributor)
    {
        try
        {
            await _UoW.DistributorRepository.AddAsync(distributor);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {
        }

        PushLog(Message(CommandResultType.CreationFailed));

        return false;
    }

    public async Task<bool> UpdateAsync(Distributor distributor)
    {
        try
        {
            var distributorDb = await _UoW.DistributorRepository.GetQuery().Where(e=>e.Id == distributor.Id).FirstOrDefaultAsync();
            if (distributorDb != null)
            {
                distributorDb.Logo = distributor.Logo;
                distributorDb.MinRecordPerCustomer = distributor.MinRecordPerCustomer;
                distributorDb.MaxRecordPerCustomer = distributor.MaxRecordPerCustomer;
                distributorDb.Policy = distributor.Policy;
                distributorDb.RecordTypes = distributor.RecordTypes;
                
                _UoW.DistributorRepository.Update(distributor);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
           
        }
        catch (Exception ex)
        {
        }

        PushLog(Message(CommandResultType.UpdateFailed));

        return false;
    }
    
    public async Task<EditDistributorUserVM?> GetDistributorAsync(string id)
    {
        return await _userManager.Users.Where(e => e.Id == id && e.Distributor != null && e.UserInfo != null && e.UserInfo.UserType == UserType.Distributor && !e.Deleted)
            .ProjectTo<EditDistributorUserVM>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    
}