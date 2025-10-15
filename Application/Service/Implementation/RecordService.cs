using System.Collections.Immutable;
using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Charts;
using Application.ViewModels.Product;
using Application.ViewModels.QRCode;
using Application.ViewModels.Record;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;
using Domain.Models.Record;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Record = Domain.Models.Record.Record;

namespace Application.Service.Implementation
{
    public class RecordService : ServiceBase<Record>, IRecordService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;

        public RecordService(IMapper mapper, UnitOfWork uoW, IMemoryCache cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }


        public async Task<bool> AddBulkAsync(int WarehouseProductGenerateQrCodeRequestId)
        {
            try
            {
                var model =
                    await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetByIdAsync(
                        WarehouseProductGenerateQrCodeRequestId);

                var records = new List<Record>();
                for (var i = 0; i < model.Quantity; i++)
                {
                    var guid = Guid.NewGuid().ToString();
                    var generatedCode = QrCodeHandler.GenerateSecureToken(guid);
                    records.Add(new Record
                    {
                        WarehouseProductGenerateQRCodeRequestId = model.Id,
                        RecordDuration = model.TimeLimit,
                        RecordLink = generatedCode,
                        RecordToken = guid,
                        CreatedById = model.CreatedById,
                        UpdatedById = model.CreatedById,
                    });
                }

                await _UoW.RecordRepository.AddRangeAsync(records);
                if (_UoW.SaveChangesAsync(isTransaction: false).Result > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.RecordRepository.GetByIdAsync(id);
                if (city != null)
                {
                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.RecordRepository.Update(city);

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

        public async Task<bool> DeleteVoiceAsync(int id, string currentUserId)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery(true).Where(e => e.Id == id)
                    .Include(e => e.RecordVideo)
                    .Include(e => e.RelatedPicture)
                    .FirstOrDefaultAsync();
                if (record != null)
                {
                    record.UpdatedById = currentUserId;
                    record.Used = false;
                    record.RecordSRC = null;
                    record.RecordURLLink = null;
                    record.PublishImage = false;
                    record.PublishVideo = false;
                    record.PublishLink = false;
                    record.PublishVoice = false;

                    if (record.RelatedPicture != null && record.RelatedPicture.Count > 0)
                    {
                        foreach (var pic in record.RelatedPicture)
                        {
                            pic.Deleted = true;
                        }
                    }

                    if (record.RecordVideo != null && record.RecordVideo.Count > 0)
                    {
                        foreach (var video in record.RecordVideo)
                        {
                            video.Deleted = true;
                        }
                    }

                    record.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.RecordRepository.Update(record);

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


        public async Task<bool> UnLockVoiceAsync(int id, string currentUserId)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery(true).Where(e => e.Id == id)
                    .Include(e => e.RecordVideo)
                    .Include(e => e.RelatedPicture)
                    .FirstOrDefaultAsync();
                if (record != null)
                {
                    record.UpdatedById = currentUserId;
                    record.Used = false;
                    record.PublishImage = false;
                    record.PublishVideo = false;
                    record.PublishLink = false;
                    record.PublishVoice = false;

                    record.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.RecordRepository.Update(record);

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
            return await _UoW.RecordRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<Result> MoveQrCodesToInvoice(Invoice invoice)
        {
            var result = new Result();
            try
            {
                if (invoice is { Items: not null } && invoice.Items.Any())
                {
                    var warehouseItemIds = invoice.Items.Select(e => e.WarehouseItemId).Distinct().ToList();
                    var invoiceItemsCount = invoice.Items.Sum(c => c.Quantity);
                    var records = await _UoW.RecordRepository.GetQuery()
                        .AsNoTracking()
                        .Where(e =>
                            !e.Used
                            && !e.Damaged
                            && e.InvoiceItemWithRecord == null
                            && e.WarehouseProductGenerateQRCodeRequest != null
                            && warehouseItemIds.Contains(e.WarehouseProductGenerateQRCodeRequest.WarehouseItemId)
                        )
                        .Include(e => e.WarehouseProductGenerateQRCodeRequest)
                        .Select(e => new
                        {
                            Id = e.Id,
                            WarehouseItemId = e.WarehouseProductGenerateQRCodeRequest.WarehouseItemId,
                        })
                        .Take(invoiceItemsCount)
                        .ToListAsync();

                    var isAvailableRecordQuantity = records?.Count >= invoice.Items.Sum(c => c.Quantity);

                    if (!isAvailableRecordQuantity)
                    {
                        result.Succeeded = false;
                        result.Error = "Please check Quantities of products";
                        return result;
                    }

                    var selectedRecords = new List<InvoiceItemWithRecord>();
                    var warehouseWithReocord = new List<(int WarehouseItemId, int RecordId)>();
                    foreach (var item in invoice.Items)
                    {
                        var recordsIdsExist = warehouseWithReocord.Where(c => c.WarehouseItemId == item.WarehouseItemId)
                            .Select(c => c.RecordId).ToList();

                        var recordItems = records
                            .Where(e => !recordsIdsExist.Contains(e.Id) && e.WarehouseItemId == item.WarehouseItemId)
                            .Take(item.Quantity).ToList();
                        if (recordItems.Any())
                        {
                            recordItems.ForEach(e =>
                            {
                                selectedRecords.Add(new InvoiceItemWithRecord
                                {
                                    RecordId = e.Id,
                                    InvoiceItemId = item.Id,
                                    CreatedById = invoice.CreatedById,
                                    UpdatedById = invoice.CreatedById,
                                });
                                warehouseWithReocord.Add((item.WarehouseItemId, e.Id));
                            });
                        }
                    }

                    if (selectedRecords.Any())
                    {
                        await _UoW.InvoiceItemWithRecordRepository.AddRangeAsync(selectedRecords);
                        if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                        {
                            PushLog(Message(CommandResultType.UpdateSuccess));

                            result.Succeeded = true;
                            return result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            result.Succeeded = false;
            result.Error = "An error occurred";
            return result;
        }


        public async Task<IEnumerable<RecordVM>?> GetRecordsByOwnerId(string userId)
        {
            return await _UoW.RecordRepository.GetQuery().AsNoTracking().Where(e => e.OwnerById == userId)
                .OrderByDescending(e => e.UpdatedOnUtc).ThenByDescending(e => e.Id)
                .ProjectTo<RecordVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<(int totalRecords, int activeRecords, int unActiveRecords)?>
            GetDashboardRecordsReportsByOwnerId(string userId)
        {
            var query = _UoW.RecordRepository.GetQuery().AsNoTracking()
                .Where(r => r.OwnerById == userId && !r.Hidden);

            var totalRecords = await query.CountAsync();
            var activeRecords = await query.CountAsync(r => r.Used);
            var unActiveRecords = totalRecords - activeRecords;

            return (totalRecords, activeRecords, unActiveRecords);
        }

        public async Task<RecordVM?> GetRecordByOwnerId(string userId, string? token = null)
        {
            var code = token != null ? Extantion.Decode(token) : null;
            var ss = await _UoW.RecordRepository.GetQuery().AsNoTracking()
                .Where(e => e.OwnerById == userId && (code == null && e.RecordLink == code))
                .OrderByDescending(e => e.UpdatedOnUtc).ThenByDescending(e => e.Id)
                //.ProjectTo<RecordVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return await _UoW.RecordRepository.GetQuery().AsNoTracking()
                .Where(e => e.OwnerById == userId && (code == null && e.RecordLink == code))
                .OrderByDescending(e => e.UpdatedOnUtc).ThenByDescending(e => e.Id)
                .ProjectTo<RecordVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }


        public async Task<bool> DeleteRecordAsync(string userId, string? token = null)
        {
            try
            {
                var code = token != null ? Extantion.Decode(token) : null;
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordLink == code && e.OwnerById == userId)
                    .FirstOrDefaultAsync();
                if (record != null)
                {
                    record.UpdatedById = userId;
                    record.Deleted = true;
                    _UoW.RecordRepository.Update(record);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
                        _cache.Remove(code);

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

        public async Task<JqueryDataTablesPagedResults<RecordVM>> GetRecords(JqueryDataTablesParameters table,
            int WarehouseItemId)
        {
            try
            {
                var q = table.Search.Value;
                return await _UoW.RecordRepository
                    .GetDataTableProjectionAsync<RecordVM>(
                        query: query => query.Where(e => e.WarehouseProductGenerateQRCodeRequest != null
                                                         && e.WarehouseProductGenerateQRCodeRequest.WarehouseItemId ==
                                                         WarehouseItemId)
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task<bool> SwitchToPrinted(int invoiceId, int invoiceItemId, List<int> unassigned)
        {
            try
            {
                var allSelectedRecord = await _UoW.RecordRepository
                    .GetQuery().Where(e =>
                        e.InvoiceItemWithRecord != null && e.InvoiceItemWithRecord.InvoiceItemId == invoiceItemId &&
                        unassigned.Contains(e.Id))
                    .ToListAsync();

                allSelectedRecord.ForEach(e => { e.Printed = true; });
                _UoW.RecordRepository.UpdateRange(allSelectedRecord);
                await _UoW.SaveChangesAsync(false);
                return true;
            }
            catch (Exception e)
            {
            }

            return false;
        }


        public async Task<JqueryDataTablesPagedResults<RecordVM>> GetInvoiceRecords(JqueryDataTablesParameters table,
            int invoiceItemId)
        {
            try
            {
                return await _UoW.RecordRepository
                    .GetDataTableProjectionAsync<RecordVM>(
                        query: query => query.Where(e =>
                            e.InvoiceItemWithRecord != null && e.InvoiceItemWithRecord.InvoiceItemId == invoiceItemId)
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }

            return null;
        }


        public async Task<JqueryDataTablesPagedResults<RecordVM>> GetInvoiceRecords(JqueryDataTablesParameters table,
            QRCodeFilter? filter)
        {
            try
            {
                filter = (filter != null && (filter.RecordLink != null ||
                                             filter.InvoiceItemWithRecordId != null)
                    ? filter
                    : null);
                if (filter is { RecordLink: not null })
                {
                    var urlToken = filter.RecordLink.Split('/').LastOrDefault();
                    if (urlToken != null)
                    {
                        filter.RecordLink = Extantion.Decode(urlToken);
                        filter.Code = QrCodeHandler.DecryptQrCode(filter.RecordLink);
                    }
                }


                return await _UoW.RecordRepository
                    .GetDataTableProjectionAsync<RecordVM>(
                        query: query => query
                            .Where(e =>
                                filter != null
                                &&
                                (
                                    e.InvoiceItemWithRecord != null
                                    && e.InvoiceItemWithRecord.InvoiceItem != null
                                    && e.InvoiceItemWithRecord.InvoiceItem.Invoice != null
                                    && e.InvoiceItemWithRecord.InvoiceItem.Invoice.Closed != true
                                    && (e.InvoiceItemWithRecord.InvoiceItem.Invoice.InvoiceStep ==
                                        InvoiceStep.Completed ||
                                        e.InvoiceItemWithRecord.InvoiceItem.Invoice.InvoiceStep ==
                                        InvoiceStep.PartiallyCompleted)
                                    && e.InvoiceItemWithRecord.InvoiceItem.Invoice.InvoiceStatus !=
                                    InvoiceStatus.ReturnUnwanted
                                    && e.InvoiceItemWithRecord.InvoiceItem.Invoice.InvoiceStatus !=
                                    InvoiceStatus.ReturnDamaged
                                )
                                &&
                                (
                                    (filter.InvoiceItemWithRecordId == null ||
                                     (e.InvoiceItemWithRecord != null &&
                                      e.InvoiceItemWithRecord.Id == filter.InvoiceItemWithRecordId))
                                    &&
                                    (filter.InvoiceItemId == null ||
                                     (e.InvoiceItemWithRecord != null &&
                                      e.InvoiceItemWithRecord.InvoiceItemId == filter.InvoiceItemId)
                                    )
                                    &&
                                    (filter.InvoiceId == null ||
                                     (e.InvoiceItemWithRecord != null &&
                                      e.InvoiceItemWithRecord.InvoiceItem != null &&
                                      e.InvoiceItemWithRecord.InvoiceItem.Invoice != null
                                      &&
                                      e.InvoiceItemWithRecord.InvoiceItem.InvoiceId == filter.InvoiceId))
                                    &&
                                    (filter.RecordLink == null ||
                                     (e.InvoiceItemWithRecord != null &&
                                      e.InvoiceItemWithRecord.Record != null &&
                                      e.InvoiceItemWithRecord.Record.RecordToken != null &&
                                      e.InvoiceItemWithRecord.Record.RecordToken == filter.Code &&
                                      e.InvoiceItemWithRecord.Record.RecordLink == filter.RecordLink))
                                )
                            ).OrderByDescending(e => e.CreatedOnUtc)
                            .ThenByDescending(e => e.Id)
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }

            return new JqueryDataTablesPagedResults<RecordVM>()
            {
                Items = new List<RecordVM>(),
                TotalSize = 0
            };
        }

        public async Task<RecordVM?> GetRecordAsync(int id, string? currentUserId = null)
        {
            PushLog(Message(CommandResultType.RequestShowQrCode) + $" Id:{id}");
            return await _UoW.RecordRepository.GetFirstProjectionAsync<RecordVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id);
        }

        public async Task<int> GetCountAsync(bool used = false)
        {
            return await _UoW.RecordRepository.GetQuery().AsNoTracking()
                .Where(e => (!used || e.Used == used) && !e.Damaged).Select(c => c.Id).CountAsync();
        }

        public async Task<int> GetDamagedCountAsync()
        {
            return await _UoW.RecordRepository.GetQuery().AsNoTracking().Where(e => e.Damaged && !e.Hidden)
                .Select(c => c.Id).CountAsync();
        }

        public async Task<int> GetSoldCountAsync()
        {
            return await _UoW.RecordRepository.GetQuery().AsNoTracking()
                .Where(e => e.InvoiceItemWithRecord != null && !e.Hidden).Select(c => c.Id).CountAsync();
        }

        public async Task<IEnumerable<RecordVM>> GetAllAsync(int WarehouseProductGenerateQRCodeRequestId,
            bool hidden = false)
        {
            return await _UoW.RecordRepository.GetProjectionAsync<RecordVM>(config: _mapper.ConfigurationProvider,
                language: "en",
                predicate: e =>
                    e.WarehouseProductGenerateQRCodeRequestId == WarehouseProductGenerateQRCodeRequestId &&
                    (hidden == false || e.Hidden != hidden));
        }

        public async Task<IEnumerable<RecordVM>> GetAllByInvoiceItemIdAsync(int invoiceItemId)
        {
            return await _UoW.RecordRepository.GetProjectionAsync<RecordVM>(config: _mapper.ConfigurationProvider,
                language: "en",
                predicate: e =>
                    e.InvoiceItemWithRecord != null && e.InvoiceItemWithRecord.InvoiceItemId == invoiceItemId &&
                    !e.Printed && !e.Used && !e.Damaged);
        }

        public async Task<IEnumerable<Domain.Models.Record.Record>> GetAllAsync(IEnumerable<int?> ids)
        {
            return await _UoW.RecordRepository.GetAsync(predicate: c => ids.Contains(c.Id), isTracked: true);
        }

        public async Task<bool> UpdateRangeAsync(IEnumerable<Record> records)
        {
            try
            {
                _UoW.RecordRepository.UpdateRange(records);
                return await _UoW.SaveChangesAsync(false) > 0;
            }
            catch (Exception ex)
            {
            }

            return false;
        }

        public async Task<RecordVM?> GetRecordByTokenAsync(string token)
        {
            try
            {
                //add cache here

                if (_cache.TryGetValue(token, out RecordVM? cachedRecord))
                {
                    return cachedRecord;
                }

                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetFirstProjectionAsync<RecordVM?>(
                    config: _mapper.ConfigurationProvider,
                    predicate: e => e.RecordToken == code && e.RecordLink == token && e.InvoiceItemWithRecord != null &&
                                    e.InvoiceItemWithRecord.InvoiceItem != null &&
                                    e.InvoiceItemWithRecord.InvoiceItem.Invoice != null &&
                                    e.InvoiceItemWithRecord.InvoiceItem.Invoice.Closed != true &&
                                    e.InvoiceItemWithRecord.InvoiceItem.Invoice.Deleted != true && !e.Damaged);

                if (record != null)
                {
                    _cache.Set(token, record, TimeSpan.FromMinutes(10)); // Cache for 10 minutes
                }

                return record;
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task<bool> UpdateRecordSRC(string token, string src)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && e.RecordLink == token && !e.Damaged).FirstOrDefaultAsync();
                if (record != null)
                {
                    record.RecordType = RecordType.Voice;
                    record.RecordSRC = src;
                    record.PublishVoice = true;
                    record.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    await ResetOtherTabsIfRecordIsSingle(token, RecordType.Voice);

                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> UpdateRecordLink(string token, string link)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && e.RecordLink == token && !e.Damaged).FirstOrDefaultAsync();
                if (record != null)
                {
                    record.RecordURLLink = link;
                    record.PublishLink = true;
                    record.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    await ResetOtherTabsIfRecordIsSingle(token, RecordType.URL);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
            }

            return false;
        }


        public async Task<string?> VisitRecordLink(string token)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && e.RecordLink == token && !e.Damaged).FirstOrDefaultAsync();
                if (record != null)
                {
                    record.RecordVisit += 1;
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                }

                return record?.RecordURLLink;
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task<bool> AddRecordToUser(int id, string userId, string token)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetByIdAsync(id);
                if (record is { OwnerById: null })
                {
                    record.OwnerById = userId;
                    record.OwnerByOnDate = Extantion.AddUtcTime();

                    if (record.RecordLink != null)
                    {
                        var recordVm = await GetRecordByTokenAsync(record.RecordLink);
                        if (recordVm != null && recordVm.RecordSetting != null)
                        {
                            var productSettings = await _UoW.ProductSettingRepository.GetQuery()
                                .Where(e => e.ProductId == recordVm.RecordSetting.ProductId).FirstOrDefaultAsync();

                            if (productSettings != null)
                            {
                                var recordSettings = new RecordSetting
                                {
                                    RecordId = record.Id,
                                    EditExpirationDays = productSettings.EditExpirationDays,
                                    RecordTypes = productSettings.RecordTypes,
                                    ProductId = productSettings.ProductId,
                                    RecordEditLimitationType = productSettings.RecordEditLimitationType,
                                    EditCount = productSettings.EditCount,
                                    Policy = productSettings.Policy,
                                    ImageCount = productSettings.ImageCount,
                                    VideoCount = productSettings.VideoCount,
                                    TimeLimit = productSettings.TimeLimit,
                                };
                                await _UoW.RecordSettingRepository.AddAsync(recordSettings);
                            }
                        }
                    }

                    _UoW.RecordRepository.Update(record);

                    await _UoW.SaveChangesAsync(false);
                    if (record.RecordLink != null) _cache.Remove(record.RecordLink.ToRecordToken());
                    _cache.Remove(token);

                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        public async Task<bool> PublishVideoAsync(string token, string? currentUserId = null)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && !e.PublishVideo && e.RecordLink == token && !e.Damaged)
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    if (record.OwnerById == null ||
                        (currentUserId != null && record.OwnerById == currentUserId))
                    {
                        record.PublishVideo = true;
                        _UoW.RecordRepository.Update(record);
                        await _UoW.SaveChangesAsync(false);
                        await ResetOtherTabsIfRecordIsSingle(token, RecordType.Video);

                        _cache.Remove(token);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> ResetVoiceAsync(int recordId, string token, string? currentUserId = null)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.Id == recordId && !e.Used &&
                                (e.OwnerById == null || e.OwnerById == currentUserId))
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    record.PublishVoice = false;
                    record.RecordSRC = null;
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> ResetImagesAsync(int recordId, string token, string? currentUserId = null)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery(true)
                    .Where(e => e.Id == recordId && !e.Used &&
                                (e.OwnerById == null || e.OwnerById == currentUserId))
                    .Include(e => e.RelatedPicture)
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    record.PublishImage = false;
                    if (record.RelatedPicture != null && record.RelatedPicture.Any())
                    {
                        foreach (var img in record.RelatedPicture)
                        {
                            img.Deleted = true;
                        }
                    }

                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        public async Task<bool> ResetVideosAsync(int recordId, string token, string? currentUserId = null)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery(true)
                    .Where(e => e.Id == recordId && !e.Used &&
                                (e.OwnerById == null || e.OwnerById == currentUserId))
                    .Include(e => e.RecordVideo)
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    record.PublishVideo = false;
                    if (record.RecordVideo != null && record.RecordVideo.Any())
                    {
                        foreach (var img in record.RecordVideo)
                        {
                            img.Deleted = true;
                        }
                    }

                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> ResetLinkAsync(int recordId, string token, string? currentUserId = null)
        {
            try
            {
                var record = await _UoW.RecordRepository.GetQuery(true)
                    .Where(e => e.Id == recordId && !e.Used &&
                                (e.OwnerById == null || e.OwnerById == currentUserId))
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    record.PublishLink = false;
                    record.RecordURLLink = null;
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> LockRecordAsync(string token, string? currentUserId = null)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && !e.Used && e.RecordLink == token && !e.Damaged)
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    if (record.OwnerById == null ||
                        (currentUserId != null && record.OwnerById == currentUserId))
                    {
                        record.Used = true;
                        record.UpdatedOnUtc = Extantion.AddUtcTime();
                        _UoW.RecordRepository.Update(record);
                        await _UoW.SaveChangesAsync(false);
                        _cache.Remove(token);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        public async Task<bool> PublishImageAsync(string token, string? currentUserId = null)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery()
                    .Where(e => e.RecordToken == code && !e.PublishImage && e.RecordLink == token && !e.Damaged)
                    .FirstOrDefaultAsync();

                if (record != null)
                {
                    if (record.OwnerById == null ||
                        (currentUserId != null && record.OwnerById == currentUserId))
                    {
                        record.PublishImage = true;
                        _UoW.RecordRepository.Update(record);
                        await _UoW.SaveChangesAsync(false);

                        await ResetOtherTabsIfRecordIsSingle(token, RecordType.Image);
                        _cache.Remove(token);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }

        public async Task<bool> RequestEditRecord(string token, string userId)
        {
            try
            {
                var code = QrCodeHandler.DecryptQrCode(token);
                var record = await _UoW.RecordRepository.GetQuery(true)
                    .Where(e => e.RecordToken == code && e.RecordLink == token && e.OwnerById == userId)
                    .Include(e => e.RecordSetting)
                    .FirstOrDefaultAsync();

                if (record is { RecordSetting.EditCount: > 0 })
                {
                    if (record.ExpirationDate > Extantion.AddUtcTime())
                    {
                        record.PublishVideo = false;
                        record.PublishImage = false;
                        record.PublishVoice = false;
                        record.PublishLink = false;
                        _UoW.RecordRepository.Update(record);
                        await _UoW.SaveChangesAsync(false);
                        return true;
                    }

                    record.PublishVideo = false;
                    record.PublishImage = false;
                    record.PublishVoice = false;
                    record.PublishLink = false;
                    record.ExpirationDate = DateTime.UtcNow.AddDays(1);
                    record.RecordSetting.EditCount -= 1;

                    _UoW.RecordSettingRepository.Update(record.RecordSetting);
                    _UoW.RecordRepository.Update(record);
                    await _UoW.SaveChangesAsync(false);
                    _cache.Remove(token);
                    return true;
                }
            }
            catch (Exception e)
            {
            }

            return false;
        }


        public async Task<List<DonutChart<int>>> GetTotalRecordsChart()
        {
            var data = await _UoW.RecordRepository.GetQuery()
                .AsNoTracking()
                .Where(c => !c.Hidden)
                .Include(c => c.InvoiceItemWithRecord)
                .Select(c => new
                {
                    c.Id,
                    c.Damaged,
                    c.Used,
                    c.InvoiceItemWithRecord,
                }).ToListAsync();

            var result = new List<DonutChart<int>>
            {
                new DonutChart<int>
                    { Label = "Available", Values = data.Where(c => c.InvoiceItemWithRecord == null).Count() },
                new DonutChart<int>
                    { Label = "Sold", Values = data.Where(c => c.InvoiceItemWithRecord != null).Count() },
                new DonutChart<int> { Label = "Damaged", Values = await GetDamagedCountAsync() },
                new DonutChart<int> { Label = "Used", Values = data.Where(c => c.Used).Count() },
            };

            return result;
        }

        private async Task<bool> ResetOtherTabsIfRecordIsSingle(string token, RecordType? type = null)
        {
            try
            {
                var recordVM = await GetRecordByTokenAsync(token);
                if (recordVM == null || recordVM.RecordSetting == null)
                {
                    return false;
                }

                var productSettingVm = await GetProductSettingAsync(recordVM.RecordSetting.ProductId);
                if (productSettingVm is { Policy: QrCodeRecordPolicy.SingleOnly })
                {
                    var record = await _UoW.RecordRepository.GetQuery(true).Where(e => e.Id == recordVM.Id)
                        .FirstOrDefaultAsync();
                    if (record != null)
                    {
                        switch (type)
                        {
                            case RecordType.Voice:
                                record.PublishVideo = false;
                                record.PublishLink = false;
                                record.PublishImage = false;
                                break;
                            case RecordType.Video:
                                record.PublishVoice = false;
                                record.PublishLink = false;
                                record.PublishImage = false;
                                break;
                            case RecordType.Image:
                                record.PublishVideo = false;
                                record.PublishLink = false;
                                record.PublishVoice = false;

                                break;
                            case RecordType.URL:
                                record.PublishVideo = false;
                                record.PublishImage = false;
                                record.PublishVoice = false;
                                break;
                            case RecordType.Note:
                                break;
                            default:
                                record.PublishVideo = false;
                                record.PublishImage = false;
                                record.PublishVoice = false;
                                record.PublishLink = false;
                                break;
                        }

                        record.Used = false;
                        record.UpdatedOnUtc = Extantion.AddUtcTime();
                        _UoW.RecordRepository.Update(record);
                        await _UoW.SaveChangesAsync(false);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
            }

            return false;
        }


        private async Task<ProductSettingVM?> GetProductSettingAsync(int productId, bool hidden = false)
        {
            var cacheKey = $"ProductSetting_{productId}_{hidden}";
            if (_cache.TryGetValue(cacheKey, out ProductSettingVM? cachedValue))
            {
                return cachedValue;
            }

            var result = await _UoW.ProductSettingRepository.GetFirstProjectionAsync<ProductSettingVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.ProductId == productId && (hidden == false || e.Hidden != hidden));

            if (result != null)
            {
                _cache.Set(cacheKey, result, TimeSpan.FromDays(1));
            }

            return result;
        }
    }
}