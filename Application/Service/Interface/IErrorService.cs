using Application.Service.Interface.Base;
using Application.ViewModels.Error;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IErrorService : IService
    {
        public Task<JqueryDataTablesPagedResults<ErrorVM>> Get(JqueryDataTablesParameters table);
        public Task AddAsync(Exception ex, string? ip = null,string? path =null, string? additionalNote = null);

    }
}
