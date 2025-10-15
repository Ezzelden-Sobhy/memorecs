using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Distributor;

public class Distributor : EntityBase<int>
{
    public string? UserId { get; set; }
    
   
    
    public int? MinRecordPerCustomer { get; set; }
    
    public int? MaxRecordPerCustomer { get; set; }
    
    public QrCodeRecordPolicy Policy { get; set; }
    
    
    public List<RecordType>? RecordTypes { get; set; }
    
    public string? Logo { get; set; }
    
    public string? QrCode { get; set; } = Guid.NewGuid().ToString();
    

    
    public ApplicationUser? User { get; set; }

    public ICollection<DistributorClient>? DistributorClients { get; set; }
}