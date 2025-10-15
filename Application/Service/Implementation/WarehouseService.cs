using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Warehouse;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Warehouse;
using Domain.Models.Warehouse.Treasury;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class WarehouseService : ServiceBase<Warehouse>, IWarehouseService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;

        public WarehouseService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }




        public async Task<bool> AddAsync(WarehouseVM warehouseVm)
        {
            try
            {
                
                //check if the name already exists
                if (await _UoW.WarehouseRepository.GetQuery().AnyAsync(x => x.Name == warehouseVm.Name))
                {
                    PushLog(Message(CommandResultType.AlreadyExists));
                    return false;
                }
                
                var Warehouse = _mapper.Map<Warehouse>(warehouseVm);
                Warehouse.Name = Warehouse?.Name?.Trim();
                await _UoW.WarehouseRepository.AddAsync(Warehouse);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                    await _UoW.WarehouseTreasuryRepository.AddAsync(new WarehouseTreasury()
                    {
                        CreatedById = Warehouse.CreatedById,
                        UpdatedById = Warehouse.UpdatedById,
                        WarehouseId = Warehouse.Id,
                        Balance = 0.00M,
                        LastBalance = 0.00M,
                        CreatedOnUtc = Extantion.AddUtcTime(),
                        UpdatedOnUtc = Extantion.AddUtcTime(),
                    });
                    await _UoW.SaveChangesAsync(isTransaction: false);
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


        public async Task<bool> UpdateAsync(WarehouseVM warehouseVm)
        {

            try
            {
                var Warehouse = await _UoW.WarehouseRepository.GetByIdAsync(warehouseVm.Id);
                if (Warehouse != null)
                {
                    Warehouse.CountryId = warehouseVm.CountryId;
                    Warehouse.CityId = warehouseVm.CountryId;
                    Warehouse.Name = warehouseVm.Name?.Trim();
                    Warehouse.Address = warehouseVm.Address;
                    Warehouse.Location = warehouseVm.Location;
                    Warehouse.DisplayOrder = warehouseVm.DisplayOrder;
                    Warehouse.Hidden = warehouseVm.Hidden;
                    Warehouse.UpdatedById = warehouseVm.UpdatedById;
                    Warehouse.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.WarehouseRepository.Update(Warehouse);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        var hasTreasury = await _UoW.WarehouseTreasuryRepository.GetQuery().AsNoTracking().AnyAsync(c => c.WarehouseId == warehouseVm.Id);

                        if (!hasTreasury)
                        {
                            await _UoW.WarehouseTreasuryRepository.AddAsync(new WarehouseTreasury()
                            {
                                CreatedById = Warehouse.CreatedById,
                                UpdatedById = Warehouse.UpdatedById,
                                WarehouseId = Warehouse.Id,
                                Balance = 0.00M,
                                LastBalance = 0.00M,
                                CreatedOnUtc = Extantion.AddUtcTime(),
                                UpdatedOnUtc = Extantion.AddUtcTime(),
                            });
                            await _UoW.SaveChangesAsync(isTransaction: false);
                        }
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
                var warehouse = await _UoW.WarehouseRepository.GetByIdAsync(id);
                if (warehouse != null)
                {

                    warehouse.UpdatedById = currentUserId;
                    warehouse.Deleted = true;
                    _UoW.WarehouseRepository.Update(warehouse);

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
            return await _UoW.WarehouseRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<bool> IsNameExistsAsync(string name)
        {
            return await _UoW.WarehouseRepository.Any(e => e.Name == name.Trim() && e.Hidden != true);
        }





        public async Task<IEnumerable<WarehouseVM>?> GetWarehouseVmAsync(string language, bool hidden = false)
        {
            return await _UoW.WarehouseRepository.GetProjectionAsync<WarehouseVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<WarehouseVM?> GetWarehouseAsync(int id, bool hidden = false)
        {
            return await _UoW.WarehouseRepository.GetFirstProjectionAsync<WarehouseVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }
        public async Task<SelectList> GetSelectListAsync(string language, int? selectedId = null)
        {
            var getCities = await GetWarehouseVmAsync(language);
            return new SelectList(getCities, "Id", "Name", selectedId);
        }
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.WarehouseRepository.GetQuery().CountAsync(e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<WarehouseVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.WarehouseRepository.GetProjectionAsync<WarehouseVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<MultiSelectList> GetMultiSelectList()
        {
            return new MultiSelectList(
                items: await _UoW.WarehouseRepository
                .GetQuery()
                .AsNoTracking()
                .Where(c => !c.Deleted && !c.Hidden)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync(),
                dataValueField: "Id",
                dataTextField: "Name");
        }


        public async Task<JqueryDataTablesPagedResults<WareHouseDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null, WareHouseFilter? filter = null)
        {
            try
            {
                var query = _db.Warehouse.Where(c => !c.Deleted).AsNoTracking();

                query = SearchOptionsProcessor<WareHouseDatatableVM, Warehouse>.Apply(query, table.Columns);
                query = SortOptionsProcessor<WareHouseDatatableVM, Warehouse>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var searchTerm = table.Search.Value.Trim().ToLower();

                    query = query.Where(e =>
                        e.City.ArName.ToLower().Contains(searchTerm) ||
                        e.City.EnName.ToLower().Contains(searchTerm) ||
                        e.Address.ToLower().Contains(searchTerm) ||
                        e.CreatedBy.Email.ToLower().Contains(searchTerm) ||
                        e.UpdatedBy.Email.ToLower().Contains(searchTerm)

                    );
                }

                query = query
                    .Where(c => (createdBy == null || c.CreatedById == createdBy)
                    && (filter.Countries == null || filter.Countries.Contains(c.CountryId))
                    && (filter.Cities == null || filter.Cities.Contains(c.CityId))
                    );

                var size = await query.Select(c => c.Id).CountAsync();

                var items = await query
                    .OrderByDescending(e => e.CreatedOnUtc)
                    .ProjectTo<WareHouseDatatableVM>(_mapper.ConfigurationProvider)
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ToListAsync();

                return new JqueryDataTablesPagedResults<WareHouseDatatableVM>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {
            }
            return new JqueryDataTablesPagedResults<WareHouseDatatableVM>
            {
                TotalSize = 0
            };
        }
    }
}