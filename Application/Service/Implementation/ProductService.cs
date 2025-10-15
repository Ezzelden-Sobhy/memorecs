using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class ProductService : ServiceBase<Product>, IProductService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;

        public ProductService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }




        public async Task<bool> AddAsync(ProductVM ProductVM)
        {
            try
            {
                var Product = _mapper.Map<Product>(ProductVM);
                await _UoW.ProductRepository.AddAsync(Product);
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


        public async Task<bool> UpdateAsync(ProductVM ProductVM)
        {

            try
            {
                var Product = await _UoW.ProductRepository.GetByIdAsync(ProductVM.Id);
                if (Product != null)
                {
                    Product.CategoryId = ProductVM.CategoryId;
                    Product.EnName = ProductVM.EnName;
                    Product.ArName = ProductVM.ArName;
                    Product.EnDescription = ProductVM.EnDescription;
                    Product.ArDescription = ProductVM.ArDescription;
                    Product.Picture = ProductVM.Picture;
                    Product.DesignTemplatePDF = ProductVM.DesignTemplatePDF;
                    Product.UseTemplate = ProductVM.UseTemplate;
                    Product.TemplateId = ProductVM.TemplateId;
                    Product.DisplayOrder = ProductVM.DisplayOrder;
                    Product.Hidden = ProductVM.Hidden;
                    Product.UpdatedById = ProductVM.UpdatedById;
                    Product.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.ProductRepository.Update(Product);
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
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var product = await _UoW.ProductRepository.GetByIdAsync(id);
                if (product != null)
                {

                    product.UpdatedById = currentUserId;
                    product.Deleted = true;
                    _UoW.ProductRepository.Update(product);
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
            return await _UoW.ProductRepository.Any(e => e.Id == id && e.Hidden != true);
        }



        public async Task<SelectList> GetProductSelectListAsync(int WarehouseId, int? selectedId = null)
        {
            var getProducts = await _UoW.ProductRepository.GetProjectionAsync<ProductListVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => (e.WarehouseItems == null || e.WarehouseItems.All(s => s.WarehouseId != WarehouseId)) && !e.Hidden);
            return new SelectList(getProducts, "Id", "Name", selectedId);
        }
        public async Task<IEnumerable<ProductVM>?> GetProductVmAsync(string language, bool hidden = false)
        {
            return await _UoW.ProductRepository.GetProjectionAsync<ProductVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<ProductVM?> GetProductAsync(int id, bool hidden = false)
        {
            return await _UoW.ProductRepository.GetFirstProjectionAsync<ProductVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }
        
        
        public async Task<string?> GetProductByInvoiceItemIdAsync(int invoiceItemId)
        {
            return await _UoW.ProductRepository.GetQuery().Where(e =>
                    e.ProductPrices != null && e.ProductPrices.Any(d =>
                        d.InvoiceItems != null && d.InvoiceItems.Any(v => v.Id == invoiceItemId)))
                .Select(e => e.DesignTemplatePDF)
                .FirstOrDefaultAsync();
                ;
        }

        public async Task<int> GetCountAsync()
        {
            return await _UoW.ProductRepository.GetQuery().AsNoTracking().Where(c => !c.Deleted).Select(c => c.Id).CountAsync();
        }


        public async Task<IEnumerable<ProductVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.ProductRepository.GetProjectionAsync<ProductVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }


        public async Task<JqueryDataTablesPagedResults<ProductDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null, ProductFilter? filter = null)
        {
            try
            {
                var query = _db.Product.Where(c => !c.Deleted).AsNoTracking();

                query = SearchOptionsProcessor<ProductDataTableVM, Product>.Apply(query, table.Columns);
                query = SortOptionsProcessor<ProductDataTableVM, Product>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var searchTerm = table.Search.Value.Trim().ToLower();

                    query = query.Where(e =>
                        e.ArName.ToLower().Contains(searchTerm) ||
                        e.EnName.ToLower().Contains(searchTerm) ||
                        e.Category.EnName.ToLower().Contains(searchTerm) ||
                        e.Category.ArName.ToLower().Contains(searchTerm) ||
                                    e.CreatedBy.Email.ToLower().Contains(searchTerm) ||
                                    e.UpdatedBy.Email.ToLower().Contains(searchTerm)

                    );
                }

                query = query.Where(c => (createdBy == null || c.CreatedById == createdBy) && (filter.Category == null || filter.Category == c.CategoryId));

                var size = await query.Select(c => c.Id).CountAsync();

                var items = await query
                    .OrderByDescending(e => e.CreatedOnUtc)
                    .ProjectTo<ProductDataTableVM>(_mapper.ConfigurationProvider)
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ToListAsync();

                return new JqueryDataTablesPagedResults<ProductDataTableVM>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {
            }
            return new JqueryDataTablesPagedResults<ProductDataTableVM>
            {
                TotalSize = 0
            };
        }
    }
}