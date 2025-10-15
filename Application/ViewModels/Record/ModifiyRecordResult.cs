namespace Application.ViewModels.Record
{
    public class ModifiyRecordResult
    {
        public bool Succeeded
        {
            get
            {
                return Errors.Count == 0;
            }
        }
        public List<string>? Errors { get; } = new List<string>();
    }
}
