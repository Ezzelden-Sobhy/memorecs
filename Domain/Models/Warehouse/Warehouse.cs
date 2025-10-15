using System.ComponentModel;
using Domain.Models.Base;


namespace Domain.Models.Warehouse;

public class Warehouse : EntityBase<int>
{
    public int CityId { get; set; }
    public int CountryId { get; set; }

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public string? Name { get; set; }
    
    public string? Address { get; set; }
    
    public string? Location { get; set; }
    
    [DefaultValue(0)]
    public int Quantity { get; set; }
    
    [DefaultValue(0)]
    public int Available { get; set; }
    
    [DefaultValue(0)]
    public int Damaged { get; set; }
    [DefaultValue(0)]
    public int Reserved { get; set; }
    [DefaultValue(0)]
    public int Sold { get; set; }
    [DefaultValue(0)]
    public int Orders { get; set; }
    
    
    [DefaultValue(0)]
    public int Requests { get; set; }
    
    [DefaultValue(0)]
    public int ApprovedRequests { get; set; }

    [DefaultValue(0)]
    public int PendingRequests { get; set; }
    
    [DefaultValue(0)]
    public int CanceledRequests { get; set; }
    
    
    public City.City? City { get; set; }
    public Country.Country? Country { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }

    public ICollection<WarehouseItem.WarehouseItem>? WarehouseItems { get; set; }
}