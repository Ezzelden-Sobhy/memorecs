using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Record;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models.Record;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class RecordPictureService : ServiceBase<RecordPicture>, IRecordPictureService
{
    private readonly UnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RecordPictureService(UnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<bool> UpdateAsync(int id, int imageDisplayOrder, int itemId)
    {
        try
        {
            var recordPicture =
                await _unitOfWork.RecordPictureRepository.GetQuery()
                    .FirstOrDefaultAsync(m => m.RecordId == itemId && m.Id == id);
            if (recordPicture != null)
            {
                recordPicture.DisplayOrder = imageDisplayOrder;
                _unitOfWork.RecordPictureRepository.Update(recordPicture);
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

    public async Task<bool> UpdateListAsync(List<RecordPictureOrderVM> model, int itemId)
    {
        try
        {
            var selectedIds = model.Select(m => m.Id).ToList();
            var recordPictures =
                await _unitOfWork.RecordPictureRepository.GetQuery()
                    .Where(m => m.RecordId == itemId && selectedIds.Contains(m.Id)).ToListAsync();
            if (recordPictures.Any())
            {
                recordPictures.ForEach(rp =>
                {
                    var vm = model.FirstOrDefault(m => m.Id == rp.Id);
                    if (vm != null)
                    {
                        rp.DisplayOrder = vm.order;
                    }
                });
                _unitOfWork.RecordPictureRepository.UpdateRange(recordPictures);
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
            var recordPicture =
                await _unitOfWork.RecordPictureRepository.GetQuery().FirstOrDefaultAsync(m => m.Id == id && m.RecordId == itemId);
            if (recordPicture != null)
            {
                recordPicture.Deleted = true;
                _unitOfWork.RecordPictureRepository.Update(recordPicture);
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

    public async Task<bool> AddAsync(int itemId, string image)
    {
        try
        {
            var recordPicture = new RecordPicture()
            {
                RecordId = itemId,
                DisplayOrder = 10,
                Image = image,
                Hidden = false,
            };

            await _unitOfWork.RecordPictureRepository.AddAsync(recordPicture);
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

    public async Task<List<RecordPictureVM>?> GetAllByRecordIdAsync(int recordId)
    {
        return await _unitOfWork.RecordPictureRepository.GetQuery().Where(m => m.RecordId == recordId)
            .OrderBy(m => m.DisplayOrder)
            .ThenByDescending(m => m.Id)
            .ProjectTo<RecordPictureVM>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
}