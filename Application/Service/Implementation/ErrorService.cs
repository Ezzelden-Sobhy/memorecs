using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels.Error;
using Data.UnitOfWork;
using Domain.Models.Error;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Implementation
{
    public class ErrorService : ServiceBase, IErrorService
    {

        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ErrorService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<JqueryDataTablesPagedResults<ErrorVM>> Get(JqueryDataTablesParameters table)
        {
           
            try
            {
                var q = table.Search.Value;
                return await _UoW.ErrorRepository
                    .GetDataTableProjectionAsync<ErrorVM>(
                        query: query => query.Where(e =>
                            e.Path!.ToLower().Contains(q) ||
                            e.IpAddress!.ToLower().Contains(q) ||
                            e.HelpLink!.ToLower().Contains(q) ||
                            e.Message!.ToLower().Contains(q) ||
                            e.Source!.ToLower().Contains(q) ||
                            e.StackTrace!.ToLower().Contains(q)
                        )
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }
            return null;
        }
        public async Task AddAsync(Exception ex, string? ip = null, string? path = null, string? additionalNote = null)
        {
                
            var err = new Error()
            {
                IpAddress = ip,
                HResult = ex.HResult,
                Message = ex.Message +"\n"+additionalNote,
                HelpLink = ex.HelpLink,
                Source = ex.Source,
                StackTrace = ex.StackTrace,
                Path = path,
            };
              
            await _UoW.ErrorRepository.AddAsync(err);
            await _UoW.SaveChangesAsync(isTransaction: false);
        }
    }
}