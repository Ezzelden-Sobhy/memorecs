using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Domain.Models;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;
using Domain.Models.Constants;
using Data.Service;
using Application.Filter;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Data.UnitOfWork;

namespace Application.Service.Implementation
{
    public class PartnerRgistrationService : ServiceBase, IPartnerRegistrationService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IEmailSender _emailSender;
        private readonly IConfigurationService _configurationRepository;
        public PartnerRgistrationService( IMapper mapper, IEmailSender emailSender, IConfigurationService configurationRepository,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _emailSender = emailSender;
            _configurationRepository = configurationRepository;
            _UoW = uoW;
        }

        public async Task<bool> AddAsync(PartnerRegistration Feedback, string? language)
        {


            await _UoW.PartnerRegistrationRepository.AddAsync(Feedback);
            var result = await _UoW.SaveChangesAsync(false) > 0;

            if (result == false)
                return false;
            try
            {
                await SendFeedbackAsync(Feedback, language);
                return true;
            }
            catch (Exception ex)
            {

            }
            return false;

        }

        private async Task<bool> SendFeedbackAsync(PartnerRegistration feedback, string? language)
        {

            var config = await _configurationRepository.GetFirstConfigurationAsync();

            if (
            config != null &&
            !string.IsNullOrWhiteSpace(config.EmailSender) &&
            !string.IsNullOrWhiteSpace(config.PasswordEmailSender) &&
            !string.IsNullOrWhiteSpace(config.Host) &&
            config.Port != null
            )
            {
                var mailForAdmin = await _UoW.BlockRepository.GetQuery()
                    .Where(e => !e.Hidden && e.BlockType == BlockType.FeedbackEmailToAdmin)
                    .Select(e => new
                    {
                        Name = language == "ar" ? e.ArName : e.EnName,
                        Content =
                            language == "ar" ? e.ArContent!
                                    .Replace("%name%", feedback.Name)
                                    //.Replace("%email%", feedback.Email)
                                    .Replace("%mobile%", feedback.Mobile)
                                    .Replace("%message%", feedback.Message)
                                :
                                e.EnContent!
                                    .Replace("%name%", feedback.Name)
                                    //.Replace("%email%", feedback.Email)
                                    .Replace("%mobile%", feedback.Mobile)
                                    .Replace("%message%", feedback.Message),

                    })
                    .FirstOrDefaultAsync();

                //var socialLinks = GetSocialMediaLinksForFeedback(config);
                var mailforUser = await _UoW.BlockRepository.GetQuery()
                    .Where(e => !e.Hidden && e.BlockType == BlockType.FeedbackEmailToUser)
                    .Select(e => new
                    {
                        Name = language == "ar" ? e.ArName : e.EnName,
                        Content = language == "ar" ?
                            e.ArContent!.Replace("%name%", feedback.Name)
                            : e.EnContent!.Replace("%name%", feedback.Name)
                    })
                    .FirstOrDefaultAsync();
                try
                {

                    await _emailSender.SendEmailAsync(
                    config.Host,
                    config.Port,
                    config.UseSSL,
                    config.EmailSender,
                    config.PasswordEmailSender,
                    config.DefaultNotificationEmails,
                    mailForAdmin?.Name,
                    mailForAdmin?.Content,
                    config.DefaultEmailName, config.DefaultEmail).ConfigureAwait(false);


                    await _emailSender.SendEmailAsync(
                    config.Host,
                    config.Port,
                    config.UseSSL,
                    config.EmailSender,
                    config.PasswordEmailSender,
                    "",
                    mailforUser?.Name,
                    mailforUser?.Content,
                    config.DefaultEmailName, config.DefaultEmail).ConfigureAwait(false);
                    return true;
                }
                catch (Exception ex)
                {

                }


            }


            return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var feedback = await _UoW.PartnerRegistrationRepository.GetByIdAsync(id);
                if (feedback != null)
                {

                    feedback.Deleted = true;
                    await _UoW.SaveChangesAsync(isTransaction: false);
                    return true;
                }


            }
            catch (Exception ex)
            {

            }
            return false;
        }


        public async Task<PartnerRegistration?> GetFeedbackAsync(int id, bool hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetFirstAsync(e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<IEnumerable<PartnerRegistration>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetAsync(predicate: e => hidden == false || e.Hidden != hidden,
                                                          orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }



        public async Task<IEnumerable<PartnerRegistrationVM>> GetFeedbacksVMAsync(bool hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetProjectionAsync<PartnerRegistrationVM>(config: _mapper.ConfigurationProvider,
                                                                                predicate: e => hidden == false || e.Hidden != hidden);


        }


        public async Task<JqueryDataTablesPagedResults<PartnerRegistrationDataTable>> GetFeedbackDataTableAsync(JqueryDataTablesParameters table)
        {

            return await _UoW.PartnerRegistrationRepository
                             .GetDataTableProjectionAsync<PartnerRegistrationDataTable>(
                                    query: query => query.Where(e =>
                                                    string.IsNullOrEmpty(table.Search.Value) ||

                                                        e.Id.ToString().Contains(table.Search.Value)
                                                        ||
                                                        e.Name!.ToLower().Contains(table.Search.Value.ToLower())

                                                    )
                                    , table: table
                                    , config: _mapper.ConfigurationProvider
                                    );


        }


        public async Task<IEnumerable<PartnerRegistrationVM>> GetFeedbackVMAsync(bool hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetProjectionAsync<PartnerRegistrationVM>(
                                                                        config: _mapper.ConfigurationProvider,
                                                                        predicate: e => hidden == false || e.Hidden != hidden);

        }


     

        public async Task<IEnumerable<PartnerRegistrationVM>> GetFeedbackVMAsync(int? id, string reason, bool? hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetQuery()
                                                .ExpressionFilter(e => e.Id == id, id)
                                                .ExpressionFilter(e => e.Hidden == hidden, hidden)
                                                .ProjectTo<PartnerRegistrationVM>(_mapper.ConfigurationProvider)
                                                .ToListAsync();

        }
        
        
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.PartnerRegistrationRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }

        public async Task<IEnumerable<PartnerRegistrationVM>> FilterFeedbackVMAsync(FeedbackFilter filter)
        {
            return await _UoW.PartnerRegistrationRepository.GetQuery()
                                                .ExpressionFilter(e => e.Id == filter.Id, filter.Id)
                                                .ExpressionFilter(e => e.Hidden == filter.inActive, filter.inActive)
                                                .ExpressionFilter(e => e.CreatedOnUtc >= filter.fromDate, filter.fromDate)
                                                .ExpressionFilter(e => e.UpdatedOnUtc <= filter.toDate, filter.toDate)
                                                .ExpressionFilter(e => e.Name.Contains(filter.Search!)
                                                                    || e.Message.Contains(filter.Search!), filter.Search)

                                                .ConditionalSkip(filter.Skip).ConditionalTake(filter.Take)
                                                .ProjectTo<PartnerRegistrationVM>(_mapper.ConfigurationProvider)
                                                .ToListAsync();

        }
    }
}
