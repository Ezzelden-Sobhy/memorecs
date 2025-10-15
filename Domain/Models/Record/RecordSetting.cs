using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Record;

public class RecordSetting : EntityBase<int>
{
    public int RecordId { get; set; }
    public int ProductId { get; set; }

    public int ImageCount { get; set; }
    
    public int VideoCount { get; set; }
    
    public int TimeLimit { get; set; }
    
    public RecordEditLimitationType RecordEditLimitationType { get; set; }
    
    public int EditCount { get; set; }
    
    public int EditExpirationDays { get; set; }
    
    public QrCodeRecordPolicy Policy { get; set; }
    
    public List<RecordType>? RecordTypes { get; set; }

    public Record? Record { get; set; }
    
}
