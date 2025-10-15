using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Invoices;
using Application.ViewModels.Treasury;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Warehouse.Treasury;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Implementation;

public class WarehouseTreasuryTransactionService : ServiceBase<WarehouseTreasuryTransaction>, IWarehouseTreasuryTransactionService
{

    private readonly UnitOfWork _UoW;
    private readonly IWarehouseTreasuryService _warehouseTreasuryService;
    private readonly IMapper _mapper;
    private readonly ReadDBContext _db;




    public WarehouseTreasuryTransactionService(UnitOfWork uoW, IWarehouseTreasuryService warehouseTreasuryService, IMapper mapper, ReadDBContext db)
    {
        _UoW = uoW;
        _warehouseTreasuryService = warehouseTreasuryService;
        _mapper = mapper;
        _db = db;
    }



    public async Task<bool> AddUpfrontTransactionAsync(InvoiceTransactionVM invoice)
    {
        try
        {
            if (invoice != null && invoice.PayType == InvoicePayType.UpFront)
            {
                WarehouseTreasury? getTreasury = await _warehouseTreasuryService.GetByWarehouseIdAsync(invoice.WarehouseId);
                if (getTreasury == null)
                {
                    var response = await _warehouseTreasuryService.AddAsync(new WarehouseTreasury()
                    {
                        CreatedById = invoice.CreatedBy,
                        UpdatedById = invoice.CreatedBy,
                        WarehouseId = invoice.WarehouseId,
                        Balance = 0,
                        LastBalance = 0,
                    });
                    if (response)
                        getTreasury = await _warehouseTreasuryService.GetByWarehouseIdAsync(invoice.WarehouseId);

                }
                if (getTreasury != null)
                {

                    var credit = invoice.Status == InvoiceStatus.RequestToSell;
                    var treasuryTransaction = SetWarehouseTransactionPrice(invoice, getTreasury, credit);

                    await _UoW.WarehouseTreasuryTransactionRepository.AddAsync(treasuryTransaction);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        getTreasury.LastBalance = getTreasury.Balance;
                        getTreasury.Balance = credit ? getTreasury.Balance += invoice.TotalPrice : getTreasury.Balance -= invoice.TotalPrice;
                        _UoW.WarehouseTreasuryRepository.Update(getTreasury);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }

            }
        }
        catch (Exception e)
        {
        }

        return false;
    }


    public async Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction)
    {
        try
        {
            if (deductTransaction != null)
            {
                WarehouseTreasury? warehouseTreasury = await _warehouseTreasuryService.GetByWarehouseIdAsync(deductTransaction.WarehouseId);

                if (warehouseTreasury != null)
                {
                    await _UoW.WarehouseTreasuryTransactionRepository.AddAsync(new WarehouseTreasuryTransaction
                    {
                        CreatedById = deductTransaction.CreatedBy,
                        UpdatedById = deductTransaction.CreatedBy,
                        WarehouseTreasuryId = warehouseTreasury.Id,
                        Amount = deductTransaction.AmounToDeduct,
                        LastBalance = warehouseTreasury.Balance,
                        TreasuryTransactionType = TransactionType.Debit,
                        TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
                        InvoiceId = deductTransaction.InvoiceId,
                        WarehouseId = deductTransaction.WarehouseId,
                    });
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        warehouseTreasury.LastBalance = warehouseTreasury.Balance;
                        warehouseTreasury.Balance += deductTransaction.AmounToDeduct;
                        _UoW.WarehouseTreasuryRepository.Update(warehouseTreasury);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }

            }
        }
        catch (Exception e)
        {
        }

        return false;
    }

    public async Task<bool> AddPartiallyTransactionAsync(InvoiceTransactionVM InvoiceTransactionVM)
    {
        try
        {
            if (InvoiceTransactionVM != null && InvoiceTransactionVM.PayType == InvoicePayType.Partially && InvoiceTransactionVM.TotalPrice > 0)
            {
                WarehouseTreasury? warehouseTreasury = await _warehouseTreasuryService.GetByWarehouseIdAsync(InvoiceTransactionVM.WarehouseId);

                if (warehouseTreasury != null)
                {
                    await _UoW.WarehouseTreasuryTransactionRepository.AddAsync(new WarehouseTreasuryTransaction
                    {
                        CreatedById = InvoiceTransactionVM.CreatedBy,
                        UpdatedById = InvoiceTransactionVM.CreatedBy,
                        WarehouseTreasuryId = warehouseTreasury.Id,
                        Amount = InvoiceTransactionVM.TotalPrice,
                        LastBalance = warehouseTreasury.Balance,
                        TreasuryTransactionType = InvoiceTransactionVM.TreasuryType,
                        TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
                        InvoiceId = InvoiceTransactionVM.InvoiceId,
                        WarehouseId = InvoiceTransactionVM.WarehouseId,
                    });
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        warehouseTreasury.LastBalance = warehouseTreasury.Balance;
                        warehouseTreasury.Balance = InvoiceTransactionVM.TreasuryType == TransactionType.Credit ? warehouseTreasury.Balance += InvoiceTransactionVM.TotalPrice : warehouseTreasury.Balance -= InvoiceTransactionVM.TotalPrice; ;
                        _UoW.WarehouseTreasuryRepository.Update(warehouseTreasury);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }

            }
        }
        catch (Exception e)
        {
        }

        return false;
    }



    private static WarehouseTreasuryTransaction SetWarehouseTransactionPrice(InvoiceTransactionVM invoice, WarehouseTreasury getTreasury, bool credit)
    {
        return new WarehouseTreasuryTransaction
        {
            CreatedById = invoice.CreatedBy,
            UpdatedById = invoice.CreatedBy,
            WarehouseTreasuryId = getTreasury.Id,
            Amount = invoice.TotalPrice,
            LastBalance = getTreasury.Balance,
            TreasuryTransactionType = credit ? TransactionType.Credit : TransactionType.Debit,
            TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
            InvoiceId = invoice.InvoiceId,
            WarehouseId = invoice.WarehouseId,
        };
    }

    public async Task<IEnumerable<TreasuryTransactionVM>> GetAllAsync(int WarehouseId)
    {
        return await _UoW.WarehouseTreauryTransaction.GetProjectionAsync<TreasuryTransactionVM>(config: _mapper.ConfigurationProvider, language: "en",
                        predicate: e => e.WarehouseId == WarehouseId,
                        orderBy: q => q.OrderBy(a => a.Id));
    }

    public async Task<JqueryDataTablesPagedResults<WareHouseTransDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, int warehouseId, ManageTreasuryFilter? filter = null)
    {
        try
        {
            DateTime? startDate = null;
            DateTime? endDate = null;
            if (filter != null && !string.IsNullOrWhiteSpace(filter.Date))
            {
                string[] dates = filter.Date.Split(" - ");
                startDate = dates[0].ConvertToDate("yyyy-MM-dd");
                endDate = dates[1].ConvertToDate("yyyy-MM-dd");
            }

            string? searchTerm = string.Empty;

            if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
            {
                searchTerm = table.Search.Value.Trim().ToLower();
            }

            return await _UoW.WarehouseTreasuryTransactionRepository.GetDataTableProjectionAsync<WareHouseTransDataTableVM>(
                query: query => query.Where(c => !c.Deleted
                && c.WarehouseId == warehouseId
                && (filter == null || filter.TransactionType == null || c.TreasuryTransactionType == filter.TransactionType.Value)
                && (string.IsNullOrWhiteSpace(searchTerm) || c.CreatedBy.Email.ToLower().Contains(searchTerm))
                && (string.IsNullOrWhiteSpace(searchTerm) || c.CreatedBy.Email.ToLower().Contains(searchTerm))
                && (startDate == null || endDate == null || c.CreatedOnUtc.Date >= startDate.Value.Date && c.CreatedOnUtc.Date <= endDate.Value.Date))
                .OrderByDescending(c => c.CreatedOnUtc)
                .ThenByDescending(c => c.Id),
                     table: table,
                     config: _mapper.ConfigurationProvider);

        }
        catch (Exception ex)
        {
        }
        return null;


    }
}
