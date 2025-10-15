using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Block;
using Domain.Models;
using Domain.Models.Constants;

namespace Application.Service.Interface
{
    public interface IBlockService : IService
    {
        Task<bool> AddBlockAsync(Block Block);
        Task<bool> DeleteBlockAsync(int id);
        IQueryable<Block> GetBlockApiAsync();
        Task<Block?> GetBlockAsync(BlockType BlockType, int id, bool hidden = false);
        Task<Block?> GetBlock(BlockType BlockType);
        Task<BlockLightVM?> GetLightBlock(BlockType BlockType, string language);

        Task<IEnumerable<Block>> GetBlocksAsync(BlockType BlockType, bool hidden = false);
        Task<bool> UpdateBlockAsync(Block Block);
        Task<bool> BlockAnyAsync(int id);
        Task<BlockVM?> GetAPIBlockVMAsync(BlockType BlockType, string? language);
        Task<bool> BlockAnyAsync(BlockType blockType);

    }
}