using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Block;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class BlockService : ServiceBase<Block>, IBlockService
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public BlockService(IMapper mapper, IMemoryCache cache, UnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _cache = cache;
            _unitOfWork = unitOfWork;
        }


        public async Task<bool> AddBlockAsync(Block Block)
        {
            await _unitOfWork.BlockRepository.AddAsync(Block);

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.CreationFailed));
            return false;
        }

        public async Task<bool> UpdateBlockAsync(Block Block)
        {
            _unitOfWork.BlockRepository.Update(Block);

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.UpdateFailed));
            return false;
        }

        public async Task<bool> DeleteBlockAsync(int id)
        {
            await _unitOfWork.BlockRepository.DeleteAsync(id);
            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.DeleteSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.DeleteFailed));
            return false;
        }


        public async Task<Block?> GetBlockAsync(BlockType BlockType, int id, bool hidden = false)
        {
            return await _unitOfWork.BlockRepository.GetFirstAsync(e =>
                e.Id == id && e.BlockType == BlockType && (hidden == false || e.Hidden != hidden));
        }


        public async Task<Block?> GetBlock(BlockType BlockType)
        {
            return await _unitOfWork.BlockRepository.GetFirstAsync(e => e.BlockType == BlockType);
        }

        public async Task<BlockLightVM?> GetLightBlock(BlockType blockType, string language)
        {
            var cacheKey = $"GetLightBlock_{blockType}_{language}";
            if (_cache.TryGetValue(cacheKey, out BlockLightVM? block))
            {
                return block;
            }

            block = await _unitOfWork.BlockRepository.GetFirstProjectionAsync<BlockLightVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.BlockType == blockType && !e.Hidden,
                ProjectionParameters: new { language });

            _cache.Set(cacheKey, block, Config.GetCacheEntryOptionDays(Config.CacheDays));
            return block;
        }

        public async Task<IEnumerable<Block>> GetBlocksAsync(BlockType BlockType, bool hidden = false)
        {
            return await _unitOfWork.BlockRepository.GetAsync(
                e => e.BlockType == BlockType && (hidden == false || e.Hidden != hidden), isTracked: false);
        }

        public IQueryable<Block> GetBlockApiAsync()
        {
            return _unitOfWork.BlockRepository.GetQuery();
        }

        public async Task<BlockVM?> GetAPIBlockVMAsync(BlockType BlockType, string? language)
        {
            return await _unitOfWork.BlockRepository.GetQuery()
                .Where(e => !e.Hidden && e.BlockType != BlockType.FeedbackEmailToAdmin &&
                            e.BlockType != BlockType.FeedbackEmailToUser && e.BlockType == BlockType)
                .OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
                .ProjectTo<BlockVM>(_mapper.ConfigurationProvider, new { language })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> BlockAnyAsync(int id)
        {
            return await _unitOfWork.BlockRepository.Any(e => e.Id == id);
        }

        public async Task<bool> BlockAnyAsync(BlockType blockType)
        {
            return await _unitOfWork.BlockRepository.GetQuery()
                .AsNoTracking()
                .Where(e => e.BlockType == blockType && !e.Hidden)
                .Select(c => c.Id)
                .FirstOrDefaultAsync() > 0;
        }
    }
}