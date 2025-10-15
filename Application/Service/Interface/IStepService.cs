using Application.Service.Interface.Base;

using Application.ViewModels.Step;


namespace Application.Service.Interface
{
    public interface IStepService : IService
    {
        public Task<IEnumerable<StepVM>> GetAllAsync();
        public Task<IEnumerable<StepLightVM>?> GetLightAsync(string language);


        public Task<StepVM?> GetAsync(int id);
        
        public Task<bool> AddAsync(StepVM  stepVM);
        
        public Task<bool> UpdateAsync(StepVM stepVM);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);
    }
}
