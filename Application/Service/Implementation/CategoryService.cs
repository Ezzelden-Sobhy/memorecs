using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Data.UnitOfWork;
using Domain.Models.Category;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Application.ViewModels.Invoices;
using System.Linq.Expressions;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using Data.Context;
using AutoMapper.QueryableExtensions;

namespace Application.Service.Implementation
{
    public class CategoryService : ServiceBase<Category>, ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;
        public CategoryService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }




        public async Task<bool> AddAsync(CategoryVM CategoryVM)
        {
            try
            { 
                var Category = _mapper.Map<Category>(CategoryVM);
                await _UoW.CategoryRepository.AddAsync(Category);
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
        

        public async Task<bool> UpdateAsync(CategoryVM CategoryVM)
        {

            try
            {
                var Category = _mapper.Map<Category>(CategoryVM);
                _UoW.CategoryRepository.Update(Category);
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
                var city = await _UoW.CategoryRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.CategoryRepository.Update(city);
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
            return await _UoW.CategoryRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }


      
        public async Task<SelectList> GetCategorySelectListAsync(int? selectedId = null)
        {
            var getCategorys = await _UoW.CategoryRepository
                .GetProjectionAsync<CategoryListVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => !e.Hidden);
            return new SelectList(getCategorys, "Id", "Name", selectedId);
        }

      

        public async Task<IEnumerable<CategoryVM>?> GetCategoryVmAsync(string language , bool hidden = false)
        {
            return await _UoW.CategoryRepository.GetProjectionAsync<CategoryVM>(config: _mapper.ConfigurationProvider,language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<CategoryVM?> GetCategoryAsync(int id, bool hidden = false)
        {
            return   await _UoW.CategoryRepository.GetFirstProjectionAsync<CategoryVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.CategoryRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<CategoryVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.CategoryRepository.GetProjectionAsync<CategoryVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        //public async Task<JqueryDataTablesPagedResults<CategoryDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null)
        //{

        //        try
        //        {

        //            return await _UoW.CategoryRepository.GetDataTableProjectionAsync<CategoryDatatableVM>(
        //                 query: query => query.Where(c => !c.Deleted
        //                 && (createdBy == null || c.CreatedById == createdBy)  && !c.Hidden)
        //                 .AsNoTracking(),
        //                 table: table,
        //                 config: _mapper.ConfigurationProvider);
        //        }
        //        catch (Exception ex)
        //        {

        //        }
        //        return null;
        //    }
        public async Task<JqueryDataTablesPagedResults<CategoryDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null)
        {
            try
            {
                var query = _db.Category.Where(c => !c.Deleted).AsNoTracking();

                query = SearchOptionsProcessor<CategoryDatatableVM, Category>.Apply(query, table.Columns);
                query = SortOptionsProcessor<CategoryDatatableVM, Category>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var searchTerm = table.Search.Value.Trim().ToLower();

                    query = query.Where(e =>
                        e.ArName.ToLower().Contains(searchTerm) ||
                        e.EnName.ToLower().Contains(searchTerm) ||
                                    e.CreatedBy.Email.ToLower().Contains(searchTerm)||
                                    e.UpdatedBy.Email.ToLower().Contains(searchTerm)

                    );
                }

                query = query.Where(c => (createdBy == null || c.CreatedById == createdBy));

                var size = await query.Select(c => c.Id).CountAsync();

                var items = await query
                    .OrderByDescending(e => e.CreatedOnUtc)
                    .ProjectTo<CategoryDatatableVM>(_mapper.ConfigurationProvider)
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ToListAsync();

                return new JqueryDataTablesPagedResults<CategoryDatatableVM>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {
            }
            return new JqueryDataTablesPagedResults<CategoryDatatableVM>
            {
                TotalSize = 0
            };
        }
    }
}