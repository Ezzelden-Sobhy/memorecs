using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IProductService : IService
    {
        public Task<IEnumerable<ProductVM>> GetAllAsync(bool hidden = false);
        public Task<SelectList> GetProductSelectListAsync(int wearhouseId, int? selectedId = null);

        Task<IEnumerable<ProductVM>?> GetProductVmAsync(string language, bool hidden = false);

        public Task<ProductVM?> GetProductAsync(int id, bool hidden = false);
        public Task<string?> GetProductByInvoiceItemIdAsync(int invoiceItemId);
        public Task<int> GetCountAsync();

        public Task<bool> AddAsync(ProductVM Product);

        public Task<bool> UpdateAsync(ProductVM Product);

        public Task<bool> DeleteAsync(int id, string currentUserId);

        public Task<bool> AnyAsync(int id);
        Task<JqueryDataTablesPagedResults<ProductDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null, ProductFilter? filter = null);

    }
}
