using Domain.Models.Base;

namespace Domain.Models.Record;

public class RecordPicture : EntityBase<int>
{
    public int RecordId { get; set; }
    
    public string? Image { get; set; }
    
    public Record? Record { get; set; }
}