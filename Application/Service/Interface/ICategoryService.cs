using Application.Service.Interface.Base;
using Application.ViewModels.Category;
using Application.ViewModels.Invoices;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ICategoryService : IService
    {
        public Task<IEnumerable<CategoryVM>> GetAllAsync(bool hidden = false);
        public Task<SelectList> GetCategorySelectListAsync(int? selectedId = null);
        
        Task<IEnumerable<CategoryVM>?> GetCategoryVmAsync(string language , bool hidden = false);
        
        public Task<CategoryVM?> GetCategoryAsync(int id, bool hidden = false);
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> AddAsync(CategoryVM Category);
        
        public Task<bool> UpdateAsync(CategoryVM Category);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
        Task<JqueryDataTablesPagedResults<CategoryDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null);

    }
}
