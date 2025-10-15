using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Group;
using Data.UnitOfWork;
using Domain.Models.Group;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class GroupService : ServiceBase<Group>, IGroupService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public GroupService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

      
        public async Task<(bool, int)> AddAsync(GroupVM GroupVM)
        {
            try
            { 
                var Group = _mapper.Map<Group>(GroupVM);

                await _UoW.GroupRepository.AddAsync(Group);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return (true, Group.Id);
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return (false, 0);

        }

        public async Task<bool> UpdateAsync(GroupVM GroupVM)
        {

            try
            {
                var Group = _mapper.Map<Group>(GroupVM);
                 _UoW.GroupRepository.Update(Group);
                 if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                 {
                     PushLog(Message(CommandResultType.UpdateSuccess));
                     return true;
                 }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var Group = await _UoW.GroupRepository.GetByIdAsync(id);
                if (Group != null)
                {

                    Group.UpdatedById = currentUserId;
                    Group.Deleted = true;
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
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.GroupRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }


        public async Task<IEnumerable<GroupLightVM>?> GetGroupVmAsync(int partnerId , bool hidden = false)
        {
            return await _UoW.GroupRepository.GetProjectionAsync<GroupLightVM>(config: _mapper.ConfigurationProvider,language: "en",
            predicate: e =>e.PartnerId == partnerId &&(hidden == false || e.Hidden != hidden));
        }

        public async Task<GroupVM?> GetGroupAsync(int id, bool hidden = false)
        {
            return   await _UoW.GroupRepository.GetFirstProjectionAsync<GroupVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
        public async Task<SelectList> GetGroupSelectListAsync(int partnerId, int? selectedId = null)
        {
            var getCities = await GetGroupVmAsync(partnerId);
            return new SelectList(getCities, "Id", "Name", selectedId);
        }

        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.GroupRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }
        public async Task<IEnumerable<GroupVM>> GetAllAsync(int partnerId,bool hidden = false)
        {
            return await _UoW.GroupRepository.GetProjectionAsync<GroupVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e =>e.PartnerId == partnerId &&(hidden == false || e.Hidden != hidden));
        }



     


    }
}
