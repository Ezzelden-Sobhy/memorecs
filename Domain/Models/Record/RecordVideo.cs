using Domain.Models.Base;

namespace Domain.Models.Record;

public class RecordVideo : EntityBase<int>
{
    public int RecordId { get; set; }
    
    public string? Image { get; set; }
    public string? Video { get; set; }
    public string? CompressedVideo { get; set; }
    
    public Record? Record { get; set; }
}