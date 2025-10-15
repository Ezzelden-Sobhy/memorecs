using Application.Service.Interface.Base;
using Application.ViewModels.Record;

namespace Application.Service.Interface;

public interface IRecordVideoService : IService
{
    public Task<bool> UpdateAsync(int id, int imageDisplayOrder, int recordId);
    public Task<bool> UpdateListAsync(List<RecordVideoOrderVM> model, int recordId);
    public Task<bool> DeleteAsync(int id, int recordId);
    public Task<bool> AddAsync(int recordId, string video);
    
    
    public Task<List<RecordVideoVM>?> GetAllByRecordIdAsync(int recordId);

}