using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Record;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Record;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class RecordVideoService : ServiceBase<RecordVideo>, IRecordVideoService
{
    private readonly UnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RecordVideoService(UnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<bool> UpdateAsync(int id, int imageDisplayOrder, int itemId)
    {
        try
        {
            var RecordVideo =
                await _unitOfWork.RecordVideoRepository.GetQuery()
                    .FirstOrDefaultAsync(m => m.RecordId == itemId && m.Id == id);
            if (RecordVideo != null)
            {
                RecordVideo.DisplayOrder = imageDisplayOrder;
                _unitOfWork.RecordVideoRepository.Update(RecordVideo);
                if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }

                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
        }
        catch (Exception ex)
        {
            PushLog(Message(CommandResultType.UpdateFailed));
        }

        return false;
    }

    public async Task<bool> UpdateListAsync(List<RecordVideoOrderVM> model, int itemId)
    {
        try
        {
            var selectedIds = model.Select(m => m.Id).ToList();
            var RecordVideos =
                await _unitOfWork.RecordVideoRepository.GetQuery()
                    .Where(m => m.RecordId == itemId && selectedIds.Contains(m.Id)).ToListAsync();
            if (RecordVideos.Any())
            {
                RecordVideos.ForEach(rp =>
                {
                    var vm = model.FirstOrDefault(m => m.Id == rp.Id);
                    if (vm != null)
                    {
                        rp.DisplayOrder = vm.order;
                    }
                });
                _unitOfWork.RecordVideoRepository.UpdateRange(RecordVideos);
                if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }

                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
        }
        catch (Exception ex)
        {
            PushLog(Message(CommandResultType.UpdateFailed));
        }

        return false;
    }

    public async Task<bool> DeleteAsync(int id, int itemId)
    {
        try
        {
            var RecordVideo =
                await _unitOfWork.RecordVideoRepository.GetQuery().FirstOrDefaultAsync(m => m.Id == id && m.RecordId == itemId);
            if (RecordVideo != null)
            {
                RecordVideo.Deleted = true;
                _unitOfWork.RecordVideoRepository.Update(RecordVideo);
                if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return true;
                }

                PushLog(Message(CommandResultType.DeleteFailed));

                return false;
            }
        }
        catch (Exception ex)
        {
            PushLog(Message(CommandResultType.DeleteFailed));
        }

        return false;
    }

    public async Task<bool> AddAsync(int itemId, string video)
    {
        try
        {
            var RecordVideo = new RecordVideo()
            {
                RecordId = itemId,
                DisplayOrder = 10,
                Video = video,
                CompressedVideo = Extantion.ToMP4(video),
                Image = Extantion.ToWebp(video),
                Hidden = false,
            };

            await _unitOfWork.RecordVideoRepository.AddAsync(RecordVideo);
            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return false;
        }
        catch (Exception e)
        {
            PushLog(Message(CommandResultType.CreationFailed));
        }

        return false;
    }

   

    public async Task<List<RecordVideoVM>?> GetAllByRecordIdAsync(int recordId)
    {
        return await _unitOfWork.RecordVideoRepository.GetQuery().Where(m => m.RecordId == recordId)
            .OrderBy(m => m.DisplayOrder)
            .ThenByDescending(m => m.Id)
            .ProjectTo<RecordVideoVM>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
}