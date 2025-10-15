using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using Data.UnitOfWork;
using Domain.Models.Product;
using Domain.Models.Record;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class ProductSettingService : ServiceBase<ProductSetting>, IProductSettingService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;

        public ProductSettingService(IMapper mapper, UnitOfWork uoW, IMemoryCache cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }


        public async Task<(bool, int)> AddAsync(ProductSettingVM ProductSettingVM)
        {
            try
            {
                var ProductSetting = _mapper.Map<ProductSetting>(ProductSettingVM);

                await _UoW.ProductSettingRepository.AddAsync(ProductSetting);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return (true, ProductSetting.Id);
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return (false, 0);
        }

        public async Task<bool> UpdateAsync(ProductSettingVM ProductSettingVM)
        {
            try
            {
                if (ProductSettingVM.Id > 0)
                {
                    var productSetting = await _UoW.ProductSettingRepository.GetQuery()
                        .Where(e => e.Id == ProductSettingVM.Id).FirstOrDefaultAsync();

                    if (productSetting == null)
                    {
                        return false;
                    }

                    productSetting.RecordTypes = ProductSettingVM.RecordTypes;
                    productSetting.Policy = ProductSettingVM.Policy;
                    productSetting.UpdatedById = ProductSettingVM.UpdatedById;
                    productSetting.ImageCount = ProductSettingVM.ImageCount;
                    productSetting.VideoCount = ProductSettingVM.VideoCount;
                    productSetting.TimeLimit = ProductSettingVM.TimeLimit;
                    productSetting.RecordEditLimitationType = ProductSettingVM.RecordEditLimitationType;
                    productSetting.EditExpirationDays = ProductSettingVM.EditExpirationDays;
                    productSetting.EditCount = ProductSettingVM.EditCount;


                    _UoW.ProductSettingRepository.Update(productSetting);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }
                else
                {
                    var ProductSetting = _mapper.Map<ProductSetting>(ProductSettingVM);

                    await _UoW.ProductSettingRepository.AddAsync(ProductSetting);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.CreationSuccess));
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


        public async Task<bool> ApplyQrSettingsAsync(int productId, CancellationToken ct = default)
        {
            if (productId <= 0)
            {
                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }

            try
            {
                var productSetting = await _UoW.ProductSettingRepository
                    .GetQuery().AsNoTracking()
                    .FirstOrDefaultAsync(s => s.ProductId == productId, ct);

                if (productSetting == null)
                {
                    PushLog(Message(CommandResultType.UpdateFailed));
                    return false;
                }

               
                var records = await _UoW.RecordRepository
                    .GetQuery( true)
                    .Where(r => r.WarehouseProductGenerateQRCodeRequest != null &&
                                r.WarehouseProductGenerateQRCodeRequest.WarehouseItem != null &&
                                r.WarehouseProductGenerateQRCodeRequest.WarehouseItem.ProductId == productId)
                    .Include(r => r.RecordSetting)
                    .ToListAsync(ct);

                if (records.Count == 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true; // nothing to do but not an error
                }

                foreach (var record in records)
                {
                    var isNew = record.RecordSetting == null || record.RecordSetting.Id == 0;

                    if (record.RecordSetting == null)
                    {
                        record.RecordSetting = new RecordSetting();
                    }

                    ApplyFromProduct(record.RecordSetting, productSetting);

                    if (isNew)
                    {
                        // New entity -> Added (do NOT Update)
                        await _UoW.RecordSettingRepository.AddAsync(record.RecordSetting);
                    }
                    else
                    {
                        // Existing entity -> Modified
                        _UoW.RecordSettingRepository.Update(record.RecordSetting);
                    }
                }

                _UoW.RecordRepository.UpdateRange(records);

                var saved = await _UoW.SaveChangesAsync(isTransaction: false) > 0;
                if (saved)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }

                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
            catch (Exception ex)
            {
                // Don’t swallow — log the error so you can diagnose
                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var ProductSetting = await _UoW.ProductSettingRepository.GetByIdAsync(id);
                if (ProductSetting != null)
                {
                    ProductSetting.UpdatedById = currentUserId;
                    ProductSetting.Deleted = true;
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
            return await _UoW.ProductSettingRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<ProductSettingVM>?> GetProductSettingsVmAsync(int productId, bool hidden = false)
        {
            return await _UoW.ProductSettingRepository.GetProjectionAsync<ProductSettingVM>(
                config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.ProductId == productId && (hidden == false || e.Hidden != hidden));
        }

        public async Task<ProductSettingVM?> GetProductSettingVmAsync(int productId, bool hidden = false)
        {
            return await _UoW.ProductSettingRepository.GetFirstProjectionAsync<ProductSettingVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.ProductId == productId && (hidden == false || e.Hidden != hidden));
        }

        public async Task<ProductSettingVM?> GetProductSettingAsync(int productId, bool hidden = false)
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

        public async Task<IEnumerable<ProductSettingVM>> GetAllAsync(int productId, bool hidden = false)
        {
            return await _UoW.ProductSettingRepository.GetProjectionAsync<ProductSettingVM>(
                config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.ProductId == productId && (hidden == false || e.Hidden != hidden));
        }

        private static void ApplyFromProduct(RecordSetting target, ProductSetting source)
        {
            target.ProductId = source.ProductId;
            target.RecordTypes = source.RecordTypes;
            target.Policy = source.Policy;
            target.ImageCount = source.ImageCount;
            target.VideoCount = source.VideoCount;
            target.TimeLimit = source.TimeLimit;
            target.RecordEditLimitationType = source.RecordEditLimitationType;
            target.EditExpirationDays = source.EditExpirationDays;
            target.EditCount = source.EditCount;
        }
    }
}