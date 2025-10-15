using Application.Service.Interface.Base;
using Application.ViewModels.Record;

namespace Application.Service.Interface;

public interface IRecordPictureService : IService
{
    public Task<bool> UpdateAsync(int id, int imageDisplayOrder, int recordId);
    public Task<bool> UpdateListAsync(List<RecordPictureOrderVM> model, int recordId);
    public Task<bool> DeleteAsync(int id, int recordId);
    public Task<bool> AddAsync(int recordId, string image);
    
    
    public Task<List<RecordPictureVM>?> GetAllByRecordIdAsync(int recordId);

}