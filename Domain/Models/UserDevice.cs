using Domain.Models.Base;

namespace Domain.Models;

public class UserDevice : EntityBase<int> {

    public string UserId { get; set; }
    public string DeviceToken { get; set; }
    public DeviceType DeviceType { get; set; }
    
    public ApplicationUser? User { get; set; }
}
