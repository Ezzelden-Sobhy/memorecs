using Domain.Models.Base;
using Domain.Models.Constants;
using Domain.Models.Expenses;
using Domain.Models.ManageUser;

namespace Domain.Models.Distributor;

public class DistributorClient : EntityBase<int>
{
    public int DistributorId { get; set; }
    
    public string? FullName { get; set; }
    
    public string? Mobile { get; set; }
    
    public string? Email { get; set; }
    
    public QrCodeRecordPolicy? Policy { get; set; }
    
    public List<RecordType>? RecordTypes { get; set; }

    public int RecordLimit { get; set; }
    
    public string? ReferenceNumber { get; set; }
    
    public Status  Status { get; set; }
    
    public string  Code { get; set; } = Guid.NewGuid().ToString();
    
    public Distributor? Distributor { get; set; }
    public UserQrCode? UserQrCode { get; set; }
    
    
    
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    
    public ApplicationUser? UpdatedBy { get; set; }
    
    
}