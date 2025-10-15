using Domain.Models.Base;
using Domain.Models.Constants;
using Domain.Models.Expenses;

namespace Domain.Models.ManageUser;

public class UserQrCode : EntityBase<int>
{
    public string? UserId { get; set; }
    
    public int? DistributorClientId { get; set; }
    
    public int? RecordId { get; set; }
    
    public Status? Status { get; set; }

    public RecordSource? RecordSource { get; set; }
    
    public Record.Record? Record { get; set; }
    
    public ApplicationUser? User { get; set; }
    
    public Distributor.DistributorClient? DistributorClient { get; set; }
    
    
  

}