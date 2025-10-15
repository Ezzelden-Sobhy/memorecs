using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Charts;
using Application.ViewModels.Lead;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.Lead;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class LeadService : ServiceBase<Lead>, ILeadService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public LeadService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }




        public async Task<bool> AddAsync(LeadVM LeadVM)
        {
            try
            {
                var Lead = _mapper.Map<Lead>(LeadVM);
                await _UoW.LeadRepository.AddAsync(Lead);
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


        public async Task<bool> UpdateAsync(LeadVM LeadVM)
        {

            try
            {
                var Lead = _mapper.Map<Lead>(LeadVM);
                _UoW.LeadRepository.Update(Lead);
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
                var city = await _UoW.LeadRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.LeadRepository.Update(city);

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
            return await _UoW.LeadRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<LeadLightVM>?> GetLeadVmAsync(string language, bool hidden = false)
        {
            return await _UoW.LeadRepository.GetProjectionAsync<LeadLightVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<LeadVM?> GetLeadAsync(int id, bool hidden = false)
        {
            return await _UoW.LeadRepository.GetFirstProjectionAsync<LeadVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }
        public async Task<SelectList> GetLeadSelectListAsync(string language, int? selectedId = null)
        {
            var getCities = await GetLeadVmAsync(language);
            return new SelectList(getCities, "Id", "Name", selectedId);
        }
        public async Task<int> GetCountAsync()
        {
            return await _UoW.LeadRepository.GetQuery().AsNoTracking().Where(c => c.Partner == null && !c.Deleted).Select(c => c.Id).CountAsync();
        }


        public async Task<IEnumerable<LeadLightVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.LeadRepository.GetProjectionAsync<LeadLightVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }



        public async Task<List<LeadStatusVM>> GetLeadStatusAsync(bool hidden = false)
        {
            //get list group of lead status count 
            return await _UoW.LeadRepository.GetQuery()
                 .Where(e => !hidden || e.Hidden != hidden)
                 .GroupBy(e => e.Status, (status, leads) => new LeadStatusVM
                 {
                     LeadStatus = status,
                     Count = leads.Count()
                 })
                 .ToListAsync();
        }


        public async Task<List<LeadSourceVM>> GetLeadSourceAsync(bool hidden = false)
        {
            //get list group of lead status count 
            return await _UoW.LeadRepository.GetQuery()
                 .Where(e => !hidden || e.Hidden != hidden)
                 .GroupBy(e => e.Source, (source, leads) => new LeadSourceVM
                 {
                     LeadSource = source,
                     Count = leads.Count()
                 })
                 .ToListAsync();
        }



        public async Task<List<DonutChart<int>>> GetTotalLeadsStatusPerMonth(DateTime startDate, DateTime endDate)
        {
            return await _UoW.LeadRepository.GetQuery()
                .AsNoTracking()
                .Where(c => !c.Hidden && c.CreatedOnUtc.Date >= startDate.Date && c.CreatedOnUtc.Date <= endDate.Date)
                .GroupBy(e => e.Status, (status, leads) => new DonutChart<int>
                {
                    Label = status.ToString(),
                    Values = leads.Count()
                })
                .ToListAsync();
        }

        public async Task<List<DonutChart<int>>> GetTotalLeadSourcePerMonth(DateTime startDate, DateTime endDate)
        {

            return await _UoW.LeadRepository.GetQuery()
                .AsNoTracking()
                .Where(c => !c.Hidden && c.CreatedOnUtc.Date >= startDate.Date && c.CreatedOnUtc.Date <= endDate.Date)
                .GroupBy(e => e.Source, (source, leads) => new DonutChart<int>
                {
                    Label = source.ToString(),
                    Values = leads.Count()
                })
                .ToListAsync();
        }
    }
}